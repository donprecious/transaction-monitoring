namespace transaction_monitoring_api.Domain.Enums;

/// <summary>
/// Action recorded when a reviewer dispositions a transaction.
/// </summary>
public enum ReviewAction
{
    Approve,
    Flag,
    Dismiss
}
