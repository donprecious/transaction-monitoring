using System.Net;
using transaction_monitoring_api.Domain.Entities;
using transaction_monitoring_api.Domain.Enums;

namespace transaction_monitoring_api.Application.FunctionalTests.Transactions;

/// <summary>
/// Exercises <c>GET /api/transactions</c> over real HTTP and asserts the wire
/// envelope (<c>isSuccess</c> / <c>data</c> / <c>message</c> / <c>errors</c>) for
/// both the happy path and validator-rejected requests.
/// </summary>
public sealed class GetTransactionsTests : TestBase
{
    [Test]
    public async Task Returns_200_with_envelope_and_paginated_data()
    {
        await TestApp.AddRangeAsync(new[]
        {
            MakeTxn("W1", 100m),
            MakeTxn("W2", 200m),
            MakeTxn("W3", 300m)
        });

        using var client = FunctionalTestSetup.CreateClient();
        using var response = await client.GetAsync("/api/transactions?pageSize=10");

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var envelope = await response.ReadEnvelopeAsync<TransactionsPage>();
        envelope.IsSuccess.ShouldBeTrue();
        envelope.Errors.ShouldBeEmpty();
        envelope.Data.ShouldNotBeNull();
        envelope.Data!.TotalCount.ShouldBe(3);
        envelope.Data.Items.Count.ShouldBe(3);
    }

    [Test]
    public async Task Returns_400_with_validation_errors_when_page_size_is_out_of_range()
    {
        using var client = FunctionalTestSetup.CreateClient();
        using var response = await client.GetAsync("/api/transactions?pageSize=0");

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var envelope = await response.ReadEnvelopeAsync<object>();
        envelope.IsSuccess.ShouldBeFalse();
        envelope.Data.ShouldBeNull();
        envelope.Message.ShouldNotBeNullOrWhiteSpace();
        envelope.Errors.ShouldNotBeEmpty();
        envelope.Errors.ShouldContain(e =>
            e.Field == nameof(Application.Transactions.Queries.GetTransactions.GetTransactionsQuery.PageSize)
            && e.Message.Contains("pageSize"));
    }

    private static Transaction MakeTxn(string wallet, decimal amount) => new()
    {
        WalletId = wallet,
        WalletName = wallet,
        Amount = amount,
        Currency = "NGN",
        TransactionType = "Outward_Transfer",
        Status = TransactionStatus.SETTLED,
        CreatedAt = DateTimeOffset.UtcNow
    };

    private sealed record TransactionsPage(
        IReadOnlyList<TransactionItem> Items,
        int PageNumber,
        int PageSize,
        int TotalCount,
        int TotalPages,
        bool HasPreviousPage,
        bool HasNextPage);

    private sealed record TransactionItem(
        int Id, string WalletId, string WalletName, decimal Amount,
        string Currency, string TransactionType, string Status,
        string? RiskLevel, DateTimeOffset CreatedAt);
}
