using transaction_monitoring_api.Domain.Entities;
using transaction_monitoring_api.Domain.Enums;

namespace transaction_monitoring_api.Application.Transactions.Queries.GetTransactions;

/// <summary>
/// Read-model shape returned to API consumers. Mirrors the database columns but
/// serialises enums as strings so the wire contract matches <c>seed.sql</c> verbatim.
/// </summary>
public sealed class TransactionDto
{
    public int Id { get; init; }
    public string WalletId { get; init; } = string.Empty;
    public string WalletName { get; init; } = string.Empty;
    public decimal Amount { get; init; }
    public string Currency { get; init; } = string.Empty;
    public string TransactionType { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public string? RiskLevel { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset? ReviewedAt { get; init; }
    public string? ReviewAction { get; init; }
    public string? ReviewNotes { get; init; }

    private class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<Transaction, TransactionDto>()
                .ForMember(d => d.Status, o => o.MapFrom(s => s.Status.ToString()))
                .ForMember(d => d.RiskLevel, o => o.MapFrom(s => s.RiskLevel.HasValue ? s.RiskLevel.Value.ToString() : null))
                .ForMember(d => d.ReviewAction, o => o.MapFrom(s => s.ReviewAction.HasValue ? s.ReviewAction.Value.ToString().ToLowerInvariant() : null));
        }
    }
}
