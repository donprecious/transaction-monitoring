namespace transaction_monitoring_api.Domain.Enums;

/// <summary>
/// Risk classification assigned to a transaction either in the seed data
/// or by the background risk-classification service.
/// </summary>
public enum RiskLevel
{
    LOW,
    MEDIUM,
    HIGH,
    CRITICAL
}
