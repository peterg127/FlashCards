using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace FlashCards.Api.DAL.Factories;

public class FlashCardsDbContextFactory : IDesignTimeDbContextFactory<FlashCardsDbContext>
{
    public FlashCardsDbContext CreateDbContext(string[] args)
    {
        // Point to your startup project's appsettings.json
        var basePath = Path.Combine(Directory.GetCurrentDirectory(), "../FlashCards.Api.App");
        var configuration = new ConfigurationBuilder()
            .SetBasePath(basePath)
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        var connectionString = configuration.GetConnectionString("DefaultConnection");

        var optionsBuilder = new DbContextOptionsBuilder<FlashCardsDbContext>();
        optionsBuilder.UseSqlServer(connectionString);

        return new FlashCardsDbContext(optionsBuilder.Options);
    }
}