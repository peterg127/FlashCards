using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.VisualStudio.TestPlatform.TestHost;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using FlashCards.Api.DAL;

namespace FlashCards.Api.EndToEndTests;

public class FlashCardsApiApplicationFactory : WebApplicationFactory<Program>
{
    protected override IHost CreateHost(IHostBuilder builder)
    {
        var dbName = $"FlashCards_Test_{Guid.NewGuid()}";

        builder.ConfigureServices(services =>
        {
            var description = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<FlashCardsDbContext>)
            );

            if ( description != null )
                services.Remove(description);

        services.AddDbContext<FlashCardsDbContext>(options =>
            options.UseSqlServer(
                $"Server=(localdb)\\mssqllocaldb;" +
                $"Database={dbName};" +
                $"Trusted_Connection=True;"
                )
            );

            var controllerAssemblyName = typeof(Program).Assembly.FullName;
            services
                .AddMvc()
                .AddApplicationPart(Assembly.Load(controllerAssemblyName));
        });

        return base.CreateHost(builder);
    }
}