using transaction_monitoring_api.Infrastructure.Data;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.AddApplicationServices();
builder.AddInfrastructureServices();
builder.AddWebServices();

var app = builder.Build();

// Materialises the EF schema and applies the embedded seed.sql on first run only.
// Row-count guarded, so this is safe to invoke on every startup.
await app.InitialiseDatabaseAsync();

app.UseCors(static b => b.AllowAnyMethod().AllowAnyHeader().AllowAnyOrigin());

app.UseFileServer();

app.MapOpenApi();
app.MapScalarApiReference();

app.UseExceptionHandler(options => { });

app.Map("/", () => Results.Redirect("/scalar"));

app.MapDefaultEndpoints();
app.MapEndpoints(typeof(Program).Assembly);

app.Run();

public partial class Program;
