using Microsoft.EntityFrameworkCore;
using Testcontainers.PostgreSql;
using transaction_monitoring_api.Infrastructure.Data;

// Placed in the assembly root namespace so NUnit's [SetUpFixture] applies to
// every test namespace in this project (NUnit scopes fixtures to the declaring
// namespace and all its descendants).
namespace transaction_monitoring_api.Infrastructure.IntegrationTests;

/// <summary>
/// Spins up a single throwaway Postgres container for the assembly's lifetime and
/// materialises the EF Core schema against it once. Individual tests obtain a fresh
/// <see cref="ApplicationDbContext"/> via <see cref="CreateDbContext"/> and call
/// <see cref="ResetAsync"/> in their <c>SetUp</c> to guarantee isolation.
/// </summary>
[SetUpFixture]
public sealed class PostgresFixture
{
    private static PostgreSqlContainer _container = null!;
    private static DbContextOptions<ApplicationDbContext> _options = null!;

    [OneTimeSetUp]
    public async Task OneTimeSetUp()
    {
        _container = new PostgreSqlBuilder("postgres:16-alpine").Build();

        await _container.StartAsync();

        _options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseNpgsql(_container.GetConnectionString())
            .Options;

        await using var db = new ApplicationDbContext(_options);
        await db.Database.EnsureCreatedAsync();
    }

    [OneTimeTearDown]
    public async Task OneTimeTearDown()
    {
        if (_container is not null)  
        {
            await _container.DisposeAsync();
        }
    }

    public static ApplicationDbContext CreateDbContext() => new(_options);

    /// <summary>
    /// Wipes the transactions table and resets the identity sequence. Runs between
    /// tests so scenarios can assert absolute counts and known identifiers.
    /// </summary>
    public static async Task ResetAsync()
    {
        await using var db = CreateDbContext();
        await db.Database.ExecuteSqlRawAsync(
            "TRUNCATE TABLE transactions RESTART IDENTITY CASCADE;");
    }
}
