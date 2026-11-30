using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace CoreApi.Data;

public class PortfolioDBContextFactory : IDesignTimeDbContextFactory<PortfolioDBContext>
{
    public PortfolioDBContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json", optional: true)
            .AddUserSecrets<PortfolioDBContextFactory>()
            .AddEnvironmentVariables()
            .Build();
        var options = new DbContextOptionsBuilder<PortfolioDBContext>()
            .UseSqlServer(configuration.GetConnectionString("PortfolioDB"))
            .Options;
        return new PortfolioDBContext(options);
    }
}
