using transaction_monitoring_api.Application.Common.Interfaces;
using transaction_monitoring_api.Application.Common.Mappings;
using transaction_monitoring_api.Application.Common.Models;
using transaction_monitoring_api.Domain.Entities;
using transaction_monitoring_api.Domain.Enums;

namespace transaction_monitoring_api.Application.Transactions.Queries.GetTransactions;

/// <summary>
/// Lists transactions with filtering (<c>status</c>, <c>riskLevel</c>, <c>from</c>, <c>to</c>),
/// sorting on any first-class column, and page-based pagination.
/// </summary>
/// <param name="Status">Filter by <see cref="TransactionStatus"/> (case-insensitive).</param>
/// <param name="RiskLevel">Filter by <see cref="Domain.Enums.RiskLevel"/>. Pass the literal "NULL"
/// to match unclassified transactions.</param>
/// <param name="From">Inclusive lower bound on <c>CreatedAt</c>.</param>
/// <param name="To">Exclusive upper bound on <c>CreatedAt</c>.</param>
/// <param name="SortBy">Column name (case-insensitive): <c>createdAt</c>, <c>amount</c>,
/// <c>walletId</c>, <c>walletName</c>, <c>status</c>, <c>riskLevel</c>, <c>reviewedAt</c>.</param>
/// <param name="SortDirection"><c>asc</c> or <c>desc</c>. Defaults to <c>desc</c>.</param>
public sealed record GetTransactionsQuery(
    string? Status = null,
    string? RiskLevel = null,
    DateTimeOffset? From = null,
    DateTimeOffset? To = null,
    string? SortBy = null,
    string? SortDirection = null,
    int PageNumber = 1,
    int PageSize = 20
) : IRequest<PaginatedList<TransactionDto>>;

public sealed class GetTransactionsQueryHandler
    : IRequestHandler<GetTransactionsQuery, PaginatedList<TransactionDto>>
{
    private readonly IApplicationDbContext _db;
    private readonly IMapper _mapper;

    public GetTransactionsQueryHandler(IApplicationDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    public async Task<PaginatedList<TransactionDto>> Handle(GetTransactionsQuery request, CancellationToken cancellationToken)
    {
        var query = _db.Transactions.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Status)
            && Enum.TryParse<TransactionStatus>(request.Status, ignoreCase: true, out var status))
        {
            query = query.Where(t => t.Status == status);
        }

        if (!string.IsNullOrWhiteSpace(request.RiskLevel))
        {
            if (string.Equals(request.RiskLevel, "NULL", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(t => t.RiskLevel == null);
            }
            else if (Enum.TryParse<RiskLevel>(request.RiskLevel, ignoreCase: true, out var risk))
            {
                query = query.Where(t => t.RiskLevel == risk);
            }
        }

        if (request.From is { } from) query = query.Where(t => t.CreatedAt >= from);
        if (request.To is { } to) query = query.Where(t => t.CreatedAt < to);

        query = ApplySort(query, request.SortBy, request.SortDirection);

        return await query
            .ProjectTo<TransactionDto>(_mapper.ConfigurationProvider)
            .PaginatedListAsync(request.PageNumber, request.PageSize, cancellationToken);
    }

    private static IQueryable<Transaction> ApplySort(IQueryable<Transaction> source, string? sortBy, string? direction)
    {
        var descending = !string.Equals(direction, "asc", StringComparison.OrdinalIgnoreCase);

        return (sortBy?.ToLowerInvariant()) switch
        {
            "amount"      => descending ? source.OrderByDescending(t => t.Amount)      : source.OrderBy(t => t.Amount),
            "walletid"    => descending ? source.OrderByDescending(t => t.WalletId)    : source.OrderBy(t => t.WalletId),
            "walletname"  => descending ? source.OrderByDescending(t => t.WalletName)  : source.OrderBy(t => t.WalletName),
            "status"      => descending ? source.OrderByDescending(t => t.Status)      : source.OrderBy(t => t.Status),
            "risklevel"   => descending ? source.OrderByDescending(t => t.RiskLevel)   : source.OrderBy(t => t.RiskLevel),
            "reviewedat"  => descending ? source.OrderByDescending(t => t.ReviewedAt)  : source.OrderBy(t => t.ReviewedAt),
            "id"          => descending ? source.OrderByDescending(t => t.Id)          : source.OrderBy(t => t.Id),
            _             => descending ? source.OrderByDescending(t => t.CreatedAt).ThenByDescending(t => t.Id)
                                        : source.OrderBy(t => t.CreatedAt).ThenBy(t => t.Id),
        };
    }
}
