using System.Reflection;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace transaction_monitoring_api.Infrastructure.Data;

public static class InitialiserExtensions
{
    /// <summary>
    /// Ensures the schema exists and seeds the demo dataset on first run. Safe to
    /// invoke on every startup: the seed is gated by a row-count check so it only
    /// executes against an empty <c>transactions</c> table.
    /// </summary>
    public static async Task InitialiseDatabaseAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();

        var initialiser = scope.ServiceProvider.GetRequiredService<ApplicationDbContextInitialiser>();

        await initialiser.InitialiseAsync();
    }
}

public class ApplicationDbContextInitialiser
{
    /// <summary>
    /// Embedded resource name for the baseline seed SQL. Matches the default logical
    /// name produced by the SDK: <c>{RootNamespace}.Data.seed.sql</c>.
    /// </summary>
    private const string SeedResourceName =
        "transaction_monitoring_api.Infrastructure.Data.seed.sql";

    private readonly ILogger<ApplicationDbContextInitialiser> _logger;
    private readonly ApplicationDbContext _context;

    public ApplicationDbContextInitialiser(ILogger<ApplicationDbContextInitialiser> logger, ApplicationDbContext context)
    {
        _logger = logger;
        _context = context;
    }

    public async Task InitialiseAsync()
    {
        try
        {
            // Schema first: idempotent against an already-created database.
            await _context.Database.EnsureCreatedAsync();

            // Seed only once — any existing row means the data has already been loaded
            // by a previous run (or by an operator), so we leave the database untouched.
            if (await _context.Transactions.AnyAsync())
            {
                _logger.LogInformation("Seed skipped: transactions table already populated.");
                return;
            }

            var sql = await LoadEmbeddedSeedAsync();
            var rows = await _context.Database.ExecuteSqlRawAsync(sql);
            _logger.LogInformation("Seed applied from embedded resource ({Rows} statements affected).", rows);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while initialising the database.");
            throw;
        }
    }

    private static async Task<string> LoadEmbeddedSeedAsync()
    {
        var assembly = typeof(ApplicationDbContextInitialiser).GetTypeInfo().Assembly;
        await using var stream = assembly.GetManifestResourceStream(SeedResourceName)
            ?? throw new InvalidOperationException(
                $"Embedded seed resource '{SeedResourceName}' was not found. " +
                "Check that Data\\seed.sql is included as <EmbeddedResource> in Infrastructure.csproj.");

        using var reader = new StreamReader(stream);
        return await reader.ReadToEndAsync();
    }
}
