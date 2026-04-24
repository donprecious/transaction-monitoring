using transaction_monitoring_api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace transaction_monitoring_api.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Transaction> Transactions { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
