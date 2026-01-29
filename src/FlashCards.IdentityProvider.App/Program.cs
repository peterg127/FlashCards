using FlashCards.IdentityProvider.App;
using FlashCards.IdentityProvider.App.Installers;
using FlashCards.IdentityProvider.BL.Installers;
using FlashCards.IdentityProvider.DAL;
using FlashCards.IdentityProvider.DAL.Extensions;
using FlashCards.IdentityProvider.DAL.Installers;
using FlashCards.Common.Extensions;
using FlashCards.IdentityProvider.App.Endpoints;
using FlashCards.IdentityProvider.App.Seeds;
using Microsoft.EntityFrameworkCore;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

Log.Information("Starting up");

try
{
    var builder = WebApplication.CreateBuilder(args);

    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
        ?? throw new ArgumentException("Missing ConnectionStrings:DefaultConnection");

    builder.Services.AddInstaller<IdentityProviderDALInstaller>(connectionString);
    builder.Services.AddInstaller<IdentityProviderBLInstaller>();
    builder.Services.AddInstaller<IdentityProviderAppInstaller>();

    builder.Host.UseSerilog((ctx, lc) => lc
        .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level}] {SourceContext}{NewLine}{Message:lj}{NewLine}{Exception}{NewLine}")
        .Enrich.FromLogContext()
        .ReadFrom.Configuration(ctx.Configuration));

    var app = builder.ConfigureServices();

    app.ConfigurePipeline();

    // Apply IdentityProvider DB migrations BEFORE role/user initialization
    using (var scope = app.Services.CreateScope())
    {
        var dbContext = scope.ServiceProvider.GetRequiredService<IdentityProviderDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

        try
        {
            await dbContext.Database.MigrateAsync();
            logger.LogInformation("IdentityProvider database migrations applied successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while migrating the IdentityProvider database.");
            throw;
        }
    }

    await app.InitializeRolesAsync();

    // Seed test users to the database
    if (app.Environment.IsDevelopment())
    {
        await IdentityDbSeeder.SeedAsync(app.Services);
    }

    app.MapGroup("api")
        .AllowAnonymous()
        .UseUserEndpoints();

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Unhandled exception");
}
finally
{
    Log.Information("Shut down complete");
    Log.CloseAndFlush();
}