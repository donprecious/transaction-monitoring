using Microsoft.EntityFrameworkCore;
using transaction_monitoring_api.Domain.Entities;
using transaction_monitoring_api.Domain.Enums;
using transaction_monitoring_api.Infrastructure.Data;
using transaction_monitoring_api.Infrastructure.Services;

namespace transaction_monitoring_api.Infrastructure.IntegrationTests.Services;

/// <summary>
/// Exercises <see cref="RiskClassificationService.ClassifyAsync(ApplicationDbContext, CancellationToken)"/>
/// against a real Postgres container. Each scenario seeds a minimal fixture, invokes a
/// single classification pass, and asserts the resulting <c>risk_level</c> values.
/// </summary>
[TestFixture]
public sealed class RiskClassificationServiceTests : IntegrationTestBase
{
    private static readonly DateTimeOffset Day = new(2026, 4, 19, 0, 0, 0, TimeSpan.Zero);

    [Test]
    public async Task Classifies_high_when_amount_exceeds_threshold_and_risk_is_null()
    {
        await SeedAsync(
            Txn("W1", 500_001m, Day.AddHours(9)),
            Txn("W1", 500_000m, Day.AddHours(10)));

        var result = await ClassifyAsync();

        result.HighFlagged.ShouldBe(1);
        result.MediumFlagged.ShouldBe(0);
        var rows = await LoadAllAsync();
        rows.Single(t => t.Amount == 500_001m).RiskLevel.ShouldBe(RiskLevel.HIGH);
        rows.Single(t => t.Amount == 500_000m).RiskLevel.ShouldBeNull();
    }

    [Test]
    public async Task Preserves_risk_already_set_even_when_high_rule_matches()
    {
        await SeedAsync(
            Txn("W1", 900_000m, Day.AddHours(8), RiskLevel.CRITICAL));

        var result = await ClassifyAsync();

        result.HighFlagged.ShouldBe(0);
        var only = (await LoadAllAsync()).Single();
        only.RiskLevel.ShouldBe(RiskLevel.CRITICAL);
    }

    [Test]
    public async Task Classifies_medium_when_wallet_has_three_same_day_transactions()
    {
        await SeedAsync(
            Txn("W1", 10m, Day.AddHours(9)),
            Txn("W1", 20m, Day.AddHours(10)),
            Txn("W1", 30m, Day.AddHours(11)));

        var result = await ClassifyAsync();

        result.MediumFlagged.ShouldBe(3);
        (await LoadAllAsync()).ShouldAllBe(t => t.RiskLevel == RiskLevel.MEDIUM);
    }

    [Test]
    public async Task Does_not_classify_medium_when_wallet_is_below_daily_threshold()
    {
        await SeedAsync(
            Txn("W1", 10m, Day.AddHours(9)),
            Txn("W1", 20m, Day.AddHours(10)));

        var result = await ClassifyAsync();

        result.MediumFlagged.ShouldBe(0);
        (await LoadAllAsync()).ShouldAllBe(t => t.RiskLevel == null);
    }

    [Test]
    public async Task Medium_rule_respects_utc_calendar_day_boundary()
    {
        // Two on 2026-04-19 UTC + one on 2026-04-20 UTC → no day has 3+.
        await SeedAsync(
            Txn("W1", 10m, Day.AddHours(22)),
            Txn("W1", 20m, Day.AddHours(23)),
            Txn("W1", 30m, Day.AddDays(1).AddHours(1)));

        var result = await ClassifyAsync();

        result.MediumFlagged.ShouldBe(0);
        (await LoadAllAsync()).ShouldAllBe(t => t.RiskLevel == null);
    }

    [Test]
    public async Task Medium_rule_flags_only_null_rows_within_a_qualifying_group()
    {
        // Four same-day rows; one already HIGH. The remaining three NULL rows
        // should all flip to MEDIUM; the HIGH row must stay untouched.
        await SeedAsync(
            Txn("W1", 10m, Day.AddHours(9)),
            Txn("W1", 20m, Day.AddHours(10)),
            Txn("W1", 30m, Day.AddHours(11)),
            Txn("W1", 900_000m, Day.AddHours(12), RiskLevel.HIGH));

        var result = await ClassifyAsync();

        result.HighFlagged.ShouldBe(0);
        result.MediumFlagged.ShouldBe(3);
        var rows = await LoadAllAsync();
        rows.Count(t => t.RiskLevel == RiskLevel.MEDIUM).ShouldBe(3);
        rows.Count(t => t.RiskLevel == RiskLevel.HIGH).ShouldBe(1);
    }

    [Test]
    public async Task Second_pass_is_a_noop_when_state_is_already_classified()
    {
        await SeedAsync(
            Txn("W1", 10m, Day.AddHours(9)),
            Txn("W1", 20m, Day.AddHours(10)),
            Txn("W1", 30m, Day.AddHours(11)),
            Txn("W2", 600_000m, Day.AddHours(12)));

        var first = await ClassifyAsync();
        first.HighFlagged.ShouldBe(1);
        first.MediumFlagged.ShouldBe(3);

        var second = await ClassifyAsync();
        second.HighFlagged.ShouldBe(0);
        second.MediumFlagged.ShouldBe(0);
    }

    [Test]
    public async Task High_rule_wins_when_a_row_qualifies_for_both_high_and_medium()
    {
        // Three same-day transactions on W1, one of which is over the HIGH threshold.
        // HIGH runs first and sets that row; MEDIUM then flags the other two.
        await SeedAsync(
            Txn("W1", 10m,       Day.AddHours(9)),
            Txn("W1", 20m,       Day.AddHours(10)),
            Txn("W1", 600_000m,  Day.AddHours(11)));

        var result = await ClassifyAsync();

        result.HighFlagged.ShouldBe(1);
        result.MediumFlagged.ShouldBe(2);
        var rows = await LoadAllAsync();
        rows.Single(t => t.Amount == 600_000m).RiskLevel.ShouldBe(RiskLevel.HIGH);
        rows.Where(t => t.Amount < 500_000m).ShouldAllBe(t => t.RiskLevel == RiskLevel.MEDIUM);
    }

    private static Transaction Txn(
        string walletId, decimal amount, DateTimeOffset createdAt, RiskLevel? risk = null) =>
        new()
        {
            WalletId = walletId,
            WalletName = walletId,
            Amount = amount,
            Currency = "NGN",
            TransactionType = "Outward_Transfer",
            Status = TransactionStatus.SETTLED,
            RiskLevel = risk,
            CreatedAt = createdAt
        };

    private static async Task SeedAsync(params Transaction[] rows)
    {
        await using var db = PostgresFixture.CreateDbContext();
        db.Transactions.AddRange(rows);
        await db.SaveChangesAsync();
    }

    private static async Task<RiskClassificationService.ClassificationResult> ClassifyAsync()
    {
        await using var db = PostgresFixture.CreateDbContext();
        return await RiskClassificationService.ClassifyAsync(db, CancellationToken.None);
    }

    private static async Task<List<Transaction>> LoadAllAsync()
    {
        await using var db = PostgresFixture.CreateDbContext();
        return await db.Transactions.AsNoTracking().ToListAsync();
    }
}
