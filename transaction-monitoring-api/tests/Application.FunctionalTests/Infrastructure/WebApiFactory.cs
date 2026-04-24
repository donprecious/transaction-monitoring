using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Hosting;

namespace transaction_monitoring_api.Application.FunctionalTests.Infrastructure;

/// <summary>
/// Boots the real Web host against a Postgres database whose connection string
/// is supplied by <see cref="FunctionalTestSetup"/>. The background
/// <c>RiskClassificationService</c> is suppressed via the <c>DisableBackgroundServices</c>
/// setting so tests can assert deterministic state.
/// </summary>
public class WebApiFactory(string connectionString) : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder
            .UseEnvironment(Environments.Development)
            .UseSetting("ConnectionStrings:transaction_monitoring_apiDb", connectionString)
            .UseSetting("DisableBackgroundServices", "true");
    }
}
