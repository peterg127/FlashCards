using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace FlashCards.Api.DAL.Factories;

public class FlashCardsDbContextFactory : IDesignTimeDbContextFactory<FlashCardsDbContext>
{
    public FlashCardsDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .AddUserSecrets<FlashCardsDbContext>(optional: true)
            .Build();

        var optionsBuilder = new DbContextOptionsBuilder<FlashCardsDbContext>();
        optionsBuilder.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
        return new FlashCardsDbContext();
    }
}