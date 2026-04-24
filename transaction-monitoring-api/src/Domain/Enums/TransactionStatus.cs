namespace transaction_monitoring_api.Domain.Enums;

/// <summary>
/// Lifecycle status of a transaction. Values are stored as strings in the database
/// to match the seed data and remain human-readable in SQL tooling.
/// </summary>
public enum TransactionStatus
{
    PENDING,
    SETTLED,
    FAILED
}
