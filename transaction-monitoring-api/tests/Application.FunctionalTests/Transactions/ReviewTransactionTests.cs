using System.Net;
using System.Net.Http.Json;
using transaction_monitoring_api.Domain.Entities;
using transaction_monitoring_api.Domain.Enums;

namespace transaction_monitoring_api.Application.FunctionalTests.Transactions;

/// <summary>
/// Exercises <c>POST /api/transactions/{id}/review</c> over real HTTP across the
/// three envelope outcomes: success (200 + data=null), validation failure
/// (400 + field-scoped errors), and missing resource (404 + resource-level error).
/// </summary>
public sealed class ReviewTransactionTests : TestBase
{
    [Test]
    public async Task Returns_200_with_envelope_and_persists_review()
    {
        var txn = MakeTxn();
        await TestApp.AddAsync(txn);

        using var client = FunctionalTestSetup.CreateClient();
        using var response = await client.PostAsJsonAsync(
            $"/api/transactions/{txn.Id}/review",
            new { action = "flag", notes = "suspicious pattern" });

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var envelope = await response.ReadEnvelopeAsync<object?>();
        envelope.IsSuccess.ShouldBeTrue();
        envelope.Data.ShouldBeNull();
        envelope.Errors.ShouldBeEmpty();

        var persisted = await TestApp.FindAsync<Transaction>(txn.Id);
        persisted.ShouldNotBeNull();
        persisted!.ReviewAction.ShouldBe(ReviewAction.Flag);
        persisted.ReviewNotes.ShouldBe("suspicious pattern");
        persisted.ReviewedAt.ShouldNotBeNull();
    }

    [Test]
    public async Task Returns_400_with_validation_errors_when_action_is_not_recognised()
    {
        var txn = MakeTxn();
        await TestApp.AddAsync(txn);

        using var client = FunctionalTestSetup.CreateClient();
        using var response = await client.PostAsJsonAsync(
            $"/api/transactions/{txn.Id}/review",
            new { action = "bogus", notes = (string?)null });

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var envelope = await response.ReadEnvelopeAsync<object>();
        envelope.IsSuccess.ShouldBeFalse();
        envelope.Data.ShouldBeNull();
        envelope.Errors.ShouldNotBeEmpty();
        envelope.Errors.ShouldContain(e => e.Field == "Action");
    }

    [Test]
    public async Task Returns_404_with_envelope_when_transaction_does_not_exist()
    {
        using var client = FunctionalTestSetup.CreateClient();
        using var response = await client.PostAsJsonAsync(
            "/api/transactions/999999/review",
            new { action = "approve", notes = (string?)null });

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        var envelope = await response.ReadEnvelopeAsync<object>();
        envelope.IsSuccess.ShouldBeFalse();
        envelope.Data.ShouldBeNull();
        envelope.Message.ShouldNotBeNullOrWhiteSpace();
        envelope.Errors.ShouldNotBeEmpty();
    }

    private static Transaction MakeTxn() => new()
    {
        WalletId = "W1",
        WalletName = "W1",
        Amount = 100m,
        Currency = "NGN",
        TransactionType = "Outward_Transfer",
        Status = TransactionStatus.SETTLED,
        CreatedAt = DateTimeOffset.UtcNow
    };
}
