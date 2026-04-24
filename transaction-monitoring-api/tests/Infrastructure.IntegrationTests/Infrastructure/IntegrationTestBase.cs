namespace transaction_monitoring_api.Infrastructure.IntegrationTests;

/// <summary>
/// Base for integration tests that share the assembly-wide <see cref="PostgresFixture"/>.
/// Truncates <c>transactions</c> before every test so scenarios start from an empty table.
/// </summary>
public abstract class IntegrationTestBase
{
    [SetUp]
    public Task ResetDatabase() => PostgresFixture.ResetAsync();
}
