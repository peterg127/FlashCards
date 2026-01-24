using FlashCards.Api.App.Extensions;
using FlashCards.Api.BL.Facades;
using FlashCards.Api.BL.Facades.Interfaces;
using FlashCards.Api.DAL.Extensions;
using FlashCards.Api.DAL.Installers;
using FlashCards.Api.DAL.Options;
using FlashCards.Api.DAL.Seeds;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.Options;
using System.Globalization;
using FlashCards.Api.App.Middlewares;
using FlashCards.Api.DAL;
using FlashCards.Common;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Configure options
ConfigureCors(builder.Services);
ConfigureLocalization(builder.Services);
// Configure validation

ConfigureOpenApiDocuments(builder.Services);
ConfigureDependencies(builder.Services, builder.Configuration);
ConfigureAuthentication(builder.Services, builder.Configuration);
// Register facades and other services
builder.Services.AddScoped<ICardFacade, CardFacade>();
builder.Services.AddScoped<IUserFacade, UserFacade>();
builder.Services.AddScoped<ICardCollectionFacade, CardCollectionFacade>();
builder.Services.AddScoped<ICardResultFacade, CardResultFacade>();
builder.Services.AddScoped<ILectureFacade, LectureFacade>();
builder.Services.AddScoped<IStatisticsFacade, StatisticsFacade>();
builder.Services.AddScoped<IDbSeeder, DbSeeder>();
builder.Services.Configure<DALOptions>(builder.Configuration.GetSection("DALOptions"));

// Build app
var app = builder.Build();

// Apply migrations automatically
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<FlashCardsDbContext>();
    try
    {
        await dbContext.Database.MigrateAsync();

        // Seed the database if needed
        var seeder = scope.ServiceProvider.GetRequiredService<IDbSeeder>();
        seeder.Seed();
    }
    catch (Exception ex)
    {
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while migrating the database.");
        throw;
    }
}

// Seed database
using (var scope = app.Services.CreateScope())
{
    var seeder = scope.ServiceProvider.GetRequiredService<IDbSeeder>();
    await seeder.SeedAsync();
}

UseSecurityFeatures(app);
UseLocalization(app);
UseRouting(app);
UseAuthenticationAndAuthorization(app);
UseEndpoints(app);
UseOpenApi(app);

app.UseMiddleware<UserSyncMiddleware>();
app.UseAuthentication();
app.UseAuthorization();

app.Run();
return;

static void ConfigureCors(IServiceCollection services)
{
    services.AddCors(options =>
    {
        options.AddDefaultPolicy(policy =>
            policy.AllowAnyOrigin()
                .AllowAnyHeader()
                .AllowAnyMethod());
    });
}


void ConfigureAuthentication(IServiceCollection services, IConfiguration config)
{
    var authority = config["IdentityOptions:Authority"];

    services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.Authority = authority;
            options.TokenValidationParameters.ValidateAudience = false;
        });

    services.AddAuthorizationBuilder();

    services.AddHttpContextAccessor();
}


static void ConfigureLocalization(IServiceCollection serviceCollection)
{
    serviceCollection.AddLocalization(options => options.ResourcesPath = string.Empty);
}

static void ConfigureOpenApiDocuments(IServiceCollection serviceCollection)
{
    serviceCollection.AddEndpointsApiExplorer();
    serviceCollection.AddOpenApiDocument();
}

static void ConfigureDependencies(IServiceCollection services, IConfiguration configuration)
{
    var connectionString = configuration.GetConnectionString("DefaultConnection")
                           ?? throw new ArgumentException("The connection string is missing");
    services.AddInstaller<ApiDALInstaller>(connectionString);
}

static void UseSecurityFeatures(IApplicationBuilder application)
{
    application.UseCors();
    application.UseHttpsRedirection();
}

static void UseLocalization(IApplicationBuilder application)
{
    application.UseRequestLocalization(new RequestLocalizationOptions
    {
        DefaultRequestCulture = new RequestCulture(new CultureInfo("en")),
        SupportedCultures = [new CultureInfo("en"), new CultureInfo("sk")]
    });

    application.UseRequestCulture();
}

static void UseRouting(IApplicationBuilder application)
{
    application.UseRouting();
}
static void UseAuthenticationAndAuthorization(IApplicationBuilder application)
{
    application.UseAuthentication();
    application.UseAuthorization();
}

static void UseEndpoints(WebApplication application)
{
    var endpointsBase = application.MapGroup("api")
        .WithOpenApi();

    var identityOptions = application.Services.GetRequiredService<IOptions<IdentityOptions>>();

    endpointsBase.UseCardEndpoints();
    endpointsBase.UseCardCollectionEndpoints();
    endpointsBase.UseCardResultEndpoints();
    endpointsBase.UseUserEndpoints();
    endpointsBase.UseLectureEndpoints();
    endpointsBase.UseStatisticsEndpoints();
}

static void UseOpenApi(WebApplication application)
{
    application.UseOpenApi();
    application.UseSwaggerUi();
}

public partial class Program { }
