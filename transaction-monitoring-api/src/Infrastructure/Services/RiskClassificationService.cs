using transaction_monitoring_api.Domain.Enums;
using transaction_monitoring_api.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace transaction_monitoring_api.Infrastructure.Services;

/// <summary>
/// Periodically classifies unreviewed transactions. Two rules are applied in order:
///  1. HIGH   – <c>amount &gt; 500,000</c>.
///  2. MEDIUM – same <c>wallet_id</c> appears 3+ times on the same calendar day.
/// Only transactions whose <c>risk_level</c> is still NULL are considered, so
/// values already set by the seed data or by previous runs are preserved.
/// </summary>
public sealed class RiskClassificationService : BackgroundService
{
    internal const decimal HighAmountThreshold = 500_000m;
    internal const int MediumWalletDailyCount = 3;
    private static readonly TimeSpan DefaultInterval = TimeSpan.FromSeconds(30);

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<RiskClassificationService> _logger;
    private readonly TimeSpan _interval;

    public RiskClassificationService(
        IServiceScopeFactory scopeFactory,
        ILogger<RiskClassificationService> logger,
        IConfiguration configuration)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;

        var configured = configuration.GetValue<int?>("RiskClassification:IntervalSeconds");
        _interval = configured is > 0 ? TimeSpan.FromSeconds(configured.Value) : DefaultInterval;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(_interval);

        do
        {
            try
            {
                await ClassifyAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Risk classification pass failed; will retry on next tick.");
            }
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }

    /// <summary>
    /// Runs a single classification pass. Exposed <c>internal</c> so it can be
    /// invoked deterministically from tests without waiting on the timer.
    /// </summary>
    internal async Task<ClassificationResult> ClassifyAsync(CancellationToken cancellationToken)
    {
        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var result = await ClassifyAsync(db, cancellationToken);

        if (result.Total > 0)
        {
            _logger.LogInformation(
                "Risk classification flagged {High} HIGH and {Medium} MEDIUM transaction(s).",
                result.HighFlagged, result.MediumFlagged);
        }
        else
        {
            _logger.LogDebug("Risk classification pass completed with no changes.");
        }

        return result;
    }

    internal static async Task<ClassificationResult> ClassifyAsync(
        ApplicationDbContext db,
        CancellationToken cancellationToken)
    {
        var highCount = await db.Transactions
            .Where(t => t.RiskLevel == null && t.Amount > HighAmountThreshold)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(t => t.RiskLevel, _ => RiskLevel.HIGH),
                cancellationToken);

        // Medium rule: 3+ transactions for the same wallet on the same UTC calendar day.
        // One round trip for improved performance 
        var mediumCount = await db.Database.ExecuteSqlInterpolatedAsync(
            $"""
             UPDATE transactions t
             SET    risk_level = 'MEDIUM'
             WHERE  t.risk_level IS NULL
               AND  (t.wallet_id, (t.created_at AT TIME ZONE 'UTC')::date) IN (
                     SELECT wallet_id, (created_at AT TIME ZONE 'UTC')::date
                     FROM   transactions
                     GROUP  BY wallet_id, (created_at AT TIME ZONE 'UTC')::date
                     HAVING COUNT(*) >= {MediumWalletDailyCount}
               )
             """,
            cancellationToken);

        return new ClassificationResult(highCount, mediumCount);
    }

    internal readonly record struct ClassificationResult(int HighFlagged, int MediumFlagged)
    {
        public int Total => HighFlagged + MediumFlagged;
    }
}
