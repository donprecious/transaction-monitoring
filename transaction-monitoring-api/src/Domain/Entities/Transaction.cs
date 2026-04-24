using transaction_monitoring_api.Domain.Enums;

namespace transaction_monitoring_api.Domain.Entities;

/// <summary>
/// A money-movement event flowing through a wallet. Mapped to the <c>transactions</c>
/// table created by <c>seed.sql</c>; column names are intentionally snake_case to
/// match the schema that ships with the assessment.
/// </summary>
public class Transaction : BaseEntity
{
    public string WalletId { get; set; } = string.Empty;

    public string WalletName { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public string Currency { get; set; } = "NGN";

    public string TransactionType { get; set; } = string.Empty;

    public TransactionStatus Status { get; set; }

    public RiskLevel? RiskLevel { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset? ReviewedAt { get; set; }

    public ReviewAction? ReviewAction { get; set; }

    public string? ReviewNotes { get; set; }
}
