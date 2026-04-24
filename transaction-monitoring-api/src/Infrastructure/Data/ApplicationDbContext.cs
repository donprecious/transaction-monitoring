using System.Reflection;
using transaction_monitoring_api.Application.Common.Interfaces;
using transaction_monitoring_api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace transaction_monitoring_api.Infrastructure.Data;

public class ApplicationDbContext : DbContext, IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Transaction> Transactions => Set<Transaction>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}
