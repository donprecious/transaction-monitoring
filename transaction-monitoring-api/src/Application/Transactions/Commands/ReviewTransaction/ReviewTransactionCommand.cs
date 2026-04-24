using transaction_monitoring_api.Application.Common.Interfaces;
using transaction_monitoring_api.Domain.Entities;
using transaction_monitoring_api.Domain.Enums;
using NotFoundException = transaction_monitoring_api.Application.Common.Exceptions.NotFoundException;

namespace transaction_monitoring_api.Application.Transactions.Commands.ReviewTransaction;

/// <summary>
/// Records an analyst's disposition on a transaction: approve, flag, or dismiss.
/// Persists <c>reviewed_at</c> (UTC), <c>review_action</c>, and optional <c>review_notes</c>.
/// </summary>
public sealed record ReviewTransactionCommand(int Id, string Action, string? Notes) : IRequest<Unit>;

public sealed class ReviewTransactionCommandHandler : IRequestHandler<ReviewTransactionCommand, Unit>
{
    private readonly IApplicationDbContext _db;
    private readonly TimeProvider _clock;

    public ReviewTransactionCommandHandler(IApplicationDbContext db, TimeProvider clock)
    {
        _db = db;
        _clock = clock;
    }

    public async Task<Unit> Handle(ReviewTransactionCommand request, CancellationToken cancellationToken)
    {
        var transaction = await _db.Transactions
            .FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Transaction), request.Id);

        // Validator guarantees the action parses; case-insensitive to accept the
        // lower-case contract specified in the assessment ("approve"/"flag"/"dismiss").
        var action = Enum.Parse<ReviewAction>(request.Action, ignoreCase: true);

        transaction.ReviewAction = action;
        transaction.ReviewNotes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim();
        transaction.ReviewedAt = _clock.GetUtcNow();

        await _db.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
