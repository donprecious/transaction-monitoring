using transaction_monitoring_api.Application.Common.Models;
using transaction_monitoring_api.Application.Transactions.Commands.ReviewTransaction;
using transaction_monitoring_api.Application.Transactions.Queries.GetTransactions;

namespace transaction_monitoring_api.Web.Endpoints;

/// <summary>
/// Endpoints over the transactions collection and individual transaction resources.
/// Routes match the contract laid out in the assessment:
///   GET  /api/transactions          – list, filter, sort, paginate
///   POST /api/transactions/{id}/review – record an analyst disposition
/// </summary>
public sealed class Transactions : IEndpointGroup
{
    public static string? RoutePrefix => "/api/transactions";

    public static void Map(RouteGroupBuilder group)
    {
        group.MapGet(GetTransactions)
            .WithSummary("List transactions with filtering, sorting and pagination.");

        group.MapPost(ReviewTransaction, "{id:int}/review")
            .WithSummary("Record an analyst's review decision on a transaction.");
    }

    private static Task<PaginatedList<TransactionDto>> GetTransactions(
        ISender sender,
        CancellationToken cancellationToken,
        string? status = null,
        string? riskLevel = null,
        DateTimeOffset? from = null,
        DateTimeOffset? to = null,
        string? sortBy = null,
        string? sortDirection = null,
        int pageNumber = 1,
        int pageSize = 20)
        => sender.Send(new GetTransactionsQuery(
            status, riskLevel, from, to, sortBy, sortDirection, pageNumber, pageSize), cancellationToken);

    private static Task ReviewTransaction(
        ISender sender,
        int id,
        ReviewTransactionRequest body,
        CancellationToken cancellationToken)
        => sender.Send(new ReviewTransactionCommand(id, body.Action, body.Notes), cancellationToken);
}

/// <summary>
/// Wire contract for <c>POST /api/transactions/{id}/review</c>. Action is a string
/// so we can reject malformed values with a 400 via FluentValidation rather than
/// letting ASP.NET produce a generic model-binding error.
/// </summary>
public sealed record ReviewTransactionRequest(string Action, string? Notes);
