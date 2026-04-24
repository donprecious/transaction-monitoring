using transaction_monitoring_api.Application.Common.Interfaces;
using transaction_monitoring_api.Domain.Enums;

namespace transaction_monitoring_api.Application.Transactions.Queries.GetSummary;

/// <summary>
/// Aggregate dashboard statistics. All counts are emitted for every enum value,
/// including zeros, so the UI can render a stable set of columns.
/// </summary>
public sealed record GetSummaryQuery : IRequest<SummaryDto>;

public sealed class SummaryDto
{
    public int TotalCount { get; init; }
    public decimal TotalAmount { get; init; }

    /// <summary>Counts keyed by <see cref="RiskLevel"/>. The key <c>"UNCLASSIFIED"</c>
    /// carries the count of transactions with a null risk level.</summary>
    public IReadOnlyDictionary<string, int> ByRiskLevel { get; init; } = new Dictionary<string, int>();

    public IReadOnlyDictionary<string, int> ByStatus { get; init; } = new Dictionary<string, int>();
}

public sealed class GetSummaryQueryHandler : IRequestHandler<GetSummaryQuery, SummaryDto>
{
    private const string Unclassified = "UNCLASSIFIED";
    private readonly IApplicationDbContext _db;

    public GetSummaryQueryHandler(IApplicationDbContext db) => _db = db;

    public async Task<SummaryDto> Handle(GetSummaryQuery request, CancellationToken cancellationToken)
    {
        var totals = await _db.Transactions
            .GroupBy(_ => 1)
            .Select(g => new { Count = g.Count(), Amount = g.Sum(t => t.Amount) })
            .FirstOrDefaultAsync(cancellationToken);

        var risk = await _db.Transactions
            .GroupBy(t => t.RiskLevel)
            .Select(g => new { g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);

        var status = await _db.Transactions
            .GroupBy(t => t.Status)
            .Select(g => new { g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);

        var byRisk = Enum.GetNames<RiskLevel>()
            .ToDictionary(n => n, _ => 0, StringComparer.Ordinal);
        byRisk[Unclassified] = 0;
        foreach (var r in risk)
        {
            var key = r.Key?.ToString() ?? Unclassified;
            byRisk[key] = r.Count;
        }

        var byStatus = Enum.GetNames<TransactionStatus>()
            .ToDictionary(n => n, _ => 0, StringComparer.Ordinal);
        foreach (var s in status)
        {
            byStatus[s.Key.ToString()] = s.Count;
        }

        return new SummaryDto
        {
            TotalCount = totals?.Count ?? 0,
            TotalAmount = totals?.Amount ?? 0m,
            ByRiskLevel = byRisk,
            ByStatus = byStatus
        };
    }
}
