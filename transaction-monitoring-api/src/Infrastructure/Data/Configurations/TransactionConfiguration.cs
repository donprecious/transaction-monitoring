using transaction_monitoring_api.Domain.Entities;
using transaction_monitoring_api.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace transaction_monitoring_api.Infrastructure.Data.Configurations;

/// <summary>
/// Maps <see cref="Transaction"/> to the <c>transactions</c> table created by <c>seed.sql</c>.
/// Column names are snake_case to match the physical schema; enums are stored as strings so
/// values remain human-readable in SQL tooling and line up with the literals in the seed.
/// </summary>
internal sealed class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.ToTable("transactions");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.Id).HasColumnName("id");

        builder.Property(t => t.WalletId)
            .HasColumnName("wallet_id")
            .IsRequired();

        builder.Property(t => t.WalletName)
            .HasColumnName("wallet_name")
            .IsRequired();

        builder.Property(t => t.Amount)
            .HasColumnName("amount")
            .HasColumnType("numeric(15,2)")
            .IsRequired();

        builder.Property(t => t.Currency)
            .HasColumnName("currency")
            .HasDefaultValue("NGN")
            .IsRequired();

        builder.Property(t => t.TransactionType)
            .HasColumnName("transaction_type")
            .IsRequired();

        builder.Property(t => t.Status)
            .HasColumnName("status")
            .HasConversion<string>()
            .IsRequired();

        builder.Property(t => t.RiskLevel)
            .HasColumnName("risk_level")
            .HasConversion(
                v => v!.Value.ToString(),
                v => (RiskLevel)Enum.Parse(typeof(RiskLevel), v));

        builder.Property(t => t.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(t => t.ReviewedAt).HasColumnName("reviewed_at");

        builder.Property(t => t.ReviewAction)
            .HasColumnName("review_action")
            .HasConversion(
                v => v!.Value.ToString().ToLowerInvariant(),
                v => (ReviewAction)Enum.Parse(typeof(ReviewAction), v, ignoreCase: true));

        builder.Property(t => t.ReviewNotes).HasColumnName("review_notes");

        builder.HasIndex(t => t.WalletId).HasDatabaseName("idx_transactions_wallet");
        builder.HasIndex(t => t.RiskLevel).HasDatabaseName("idx_transactions_risk");
        builder.HasIndex(t => t.CreatedAt).HasDatabaseName("idx_transactions_created");
    }
}
