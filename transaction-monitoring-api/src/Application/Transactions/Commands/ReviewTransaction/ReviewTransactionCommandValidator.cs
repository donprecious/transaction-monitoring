using transaction_monitoring_api.Domain.Enums;

namespace transaction_monitoring_api.Application.Transactions.Commands.ReviewTransaction;

public sealed class ReviewTransactionCommandValidator : AbstractValidator<ReviewTransactionCommand>
{
    public const int MaxNotesLength = 2000;

    private static readonly string[] AllowedActions =
        Enum.GetNames<ReviewAction>().Select(n => n.ToLowerInvariant()).ToArray();

    public ReviewTransactionCommandValidator()
    {
        RuleFor(c => c.Id)
            .GreaterThan(0)
            .WithMessage("id must be a positive integer.");

        RuleFor(c => c.Action)
            .NotEmpty()
            .WithMessage("action is required.")
            .Must(a => !string.IsNullOrWhiteSpace(a)
                       && Enum.TryParse<ReviewAction>(a, ignoreCase: true, out _))
            .WithMessage($"action must be one of: {string.Join(", ", AllowedActions)}.");

        RuleFor(c => c.Notes)
            .MaximumLength(MaxNotesLength)
            .When(c => !string.IsNullOrEmpty(c.Notes))
            .WithMessage($"notes must be at most {MaxNotesLength} characters.");
    }
}
