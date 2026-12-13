using System.Net;
using System.Net.Http.Json;
using CoreApi.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;

namespace OP_1_PORTFOLIO_SITE.UnitTests;

public class PortfolioApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly string databaseName = "PortfolioTests_" + Guid.NewGuid().ToString("N");
    private string connectionString = string.Empty;

    public async Task InitializeAsync()
    {
        var configuration = new ConfigurationBuilder().AddUserSecrets<Program>()
            .AddEnvironmentVariables().Build();
        var original = configuration.GetConnectionString("PortfolioDB")
            ?? throw new InvalidOperationException("Stel eerst ConnectionStrings:PortfolioDB in met user secrets.");
        var connection = new SqlConnectionStringBuilder(original) { InitialCatalog = databaseName };
        connectionString = connection.ConnectionString;
        await using var db = CreateContext();
        await db.Database.MigrateAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.ConfigureLogging(logging => logging.ClearProviders());
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<PortfolioDBContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<PortfolioDBContext>>();
            services.AddDbContext<PortfolioDBContext>(options => options.UseSqlServer(connectionString));
        });
    }

    public HttpClient NewClient() => CreateClient(new WebApplicationFactoryClientOptions
    {
        BaseAddress = new Uri("https://localhost"),
        AllowAutoRedirect = false,
        HandleCookies = true
    });

    public async Task<(string Email, string Password)> RegisterAsync(HttpClient client)
    {
        string email = $"test-{Guid.NewGuid():N}@example.test";
        string password = Guid.NewGuid().ToString("N") + "aA1!";
        var response = await client.PostAsJsonAsync("/api/auth/register", new { email, password });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (email, password);
    }

    public async Task<HttpClient> SignedInAsync(string role)
    {
        var client = NewClient();
        var account = await RegisterAsync(client);
        if (role != "Gast")
            await RoleSetup.AssignAsync(Services, account.Email, role);
        var response = await client.PostAsJsonAsync("/api/auth/login", new { account.Email, account.Password });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return client;
    }

    private PortfolioDBContext CreateContext() => new(new DbContextOptionsBuilder<PortfolioDBContext>()
        .UseSqlServer(connectionString).Options);

    async Task IAsyncLifetime.DisposeAsync()
    {
        await base.DisposeAsync();
        await using var db = CreateContext();
        if (db.Database.GetDbConnection().Database != databaseName || !databaseName.StartsWith("PortfolioTests_"))
            throw new InvalidOperationException("Alleen de eigen tijdelijke testdatabase mag worden verwijderd.");
        await db.Database.EnsureDeletedAsync();
    }
}
