using System.Net;
using transaction_monitoring_api.Domain.Entities;
using transaction_monitoring_api.Domain.Enums;

namespace transaction_monitoring_api.Application.FunctionalTests.Transactions;

/// <summary>
/// Exercises <c>GET /api/summary</c> over real HTTP. The handler always returns a
/// 200, so this suite focuses on asserting the envelope shape and the content of
/// the aggregate payload against a known seed.
/// </summary>
public sealed class GetSummaryTests : TestBase
{
    [Test]
    public async Task Returns_200_with_envelope_and_aggregate_counts()
    {
        await TestApp.AddRangeAsync(new[]
        {
            MakeTxn(100m,     TransactionStatus.SETTLED,  RiskLevel.HIGH),
            MakeTxn(200m,     TransactionStatus.SETTLED,  RiskLevel.MEDIUM),
            MakeTxn(50m,      TransactionStatus.PENDING,  null),
        });

        using var client = FunctionalTestSetup.CreateClient();
        using var response = await client.GetAsync("/api/summary");

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var envelope = await response.ReadEnvelopeAsync<Summary>();
        envelope.IsSuccess.ShouldBeTrue();
        envelope.Errors.ShouldBeEmpty();
        envelope.Data.ShouldNotBeNull();
        envelope.Data!.TotalCount.ShouldBe(3);
        envelope.Data.TotalAmount.ShouldBe(350m);
        envelope.Data.ByRiskLevel["HIGH"].ShouldBe(1);
        envelope.Data.ByRiskLevel["MEDIUM"].ShouldBe(1);
        envelope.Data.ByRiskLevel["UNCLASSIFIED"].ShouldBe(1);
        envelope.Data.ByStatus["SETTLED"].ShouldBe(2);
        envelope.Data.ByStatus["PENDING"].ShouldBe(1);
    }

    private static Transaction MakeTxn(decimal amount, TransactionStatus status, RiskLevel? risk) => new()
    {
        WalletId = "W",
        WalletName = "W",
        Amount = amount,
        Currency = "NGN",
        TransactionType = "Outward_Transfer",
        Status = status,
        RiskLevel = risk,
        CreatedAt = DateTimeOffset.UtcNow
    };

    private sealed record Summary(
        int TotalCount,
        decimal TotalAmount,
        IReadOnlyDictionary<string, int> ByRiskLevel,
        IReadOnlyDictionary<string, int> ByStatus);
}
