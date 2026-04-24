using transaction_monitoring_api.Domain.Enums;

namespace transaction_monitoring_api.Application.Transactions.Queries.GetTransactions;

public sealed class GetTransactionsQueryValidator : AbstractValidator<GetTransactionsQuery>
{
    private static readonly string[] AllowedSortColumns =
    {
        "createdAt", "amount", "walletId", "walletName",
        "status", "riskLevel", "reviewedAt", "id"
    };

    private static readonly string[] AllowedDirections = { "asc", "desc" };

    public GetTransactionsQueryValidator()
    {
        RuleFor(q => q.PageNumber)
            .GreaterThanOrEqualTo(1)
            .WithMessage("pageNumber must be 1 or greater.");

        RuleFor(q => q.PageSize)
            .InclusiveBetween(1, 200)
            .WithMessage("pageSize must be between 1 and 200.");

        RuleFor(q => q.Status)
            .Must(v => string.IsNullOrWhiteSpace(v) || Enum.TryParse<TransactionStatus>(v, ignoreCase: true, out _))
            .WithMessage("status must be one of PENDING, SETTLED, FAILED.");

        RuleFor(q => q.RiskLevel)
            .Must(v => string.IsNullOrWhiteSpace(v)
                       || string.Equals(v, "NULL", StringComparison.OrdinalIgnoreCase)
                       || Enum.TryParse<RiskLevel>(v, ignoreCase: true, out _))
            .WithMessage("riskLevel must be one of LOW, MEDIUM, HIGH, CRITICAL, or NULL.");

        RuleFor(q => q.SortBy)
            .Must(v => string.IsNullOrWhiteSpace(v)
                       || AllowedSortColumns.Any(c => string.Equals(c, v, StringComparison.OrdinalIgnoreCase)))
            .WithMessage($"sortBy must be one of: {string.Join(", ", AllowedSortColumns)}.");

        RuleFor(q => q.SortDirection)
            .Must(v => string.IsNullOrWhiteSpace(v)
                       || AllowedDirections.Any(d => string.Equals(d, v, StringComparison.OrdinalIgnoreCase)))
            .WithMessage("sortDirection must be 'asc' or 'desc'.");

        RuleFor(q => q)
            .Must(q => !(q.From.HasValue && q.To.HasValue) || q.From <= q.To)
            .WithMessage("'from' must be less than or equal to 'to'.")
            .WithName("dateRange");
    }
}
