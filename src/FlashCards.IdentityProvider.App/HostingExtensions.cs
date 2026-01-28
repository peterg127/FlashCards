using FlashCards.IdentityProvider.App.Services;
using Serilog;
using Serilog.Filters;
using System.Globalization;
using Flashcards.IdentityProvider.App.Services;
using FlashCards.IdentityProvider.DAL.Entities;
using Microsoft.AspNetCore.Identity;

namespace FlashCards.IdentityProvider.App
{
    internal static class HostingExtensions
    {
        public static WebApplicationBuilder ConfigureLogging(this WebApplicationBuilder builder)
        {
            // Set up logging to write regular entries to console, and diagnostics data to a file.
            // See https://docs.duendesoftware.com/identityserver/diagnostics/data
            builder.Host.UseSerilog((ctx, lc) =>
            {
                lc.WriteTo.Logger(consoleLogger =>
                {
                    consoleLogger.WriteTo.Console(
                        outputTemplate: "[{Timestamp:HH:mm:ss} {Level}] {SourceContext}{NewLine}{Message:lj}{NewLine}{Exception}{NewLine}",
                        formatProvider: CultureInfo.InvariantCulture);
                    if (builder.Environment.IsDevelopment())
                    {
                        consoleLogger.Filter.ByExcluding(Matching.FromSource("Duende.IdentityServer.Diagnostics.Summary"));
                    }
                });
                if (builder.Environment.IsDevelopment())
                {
                    lc.WriteTo.Logger(fileLogger =>
                    {
                        fileLogger
                            .WriteTo.File("./diagnostics/diagnostic.log", rollingInterval: RollingInterval.Day,
                                fileSizeLimitBytes: 1024 * 1024 * 10, // 10 MB
                                rollOnFileSizeLimit: true,
                                outputTemplate: "[{Timestamp:HH:mm:ss} {Level}] {SourceContext}{NewLine}{Message:lj}{NewLine}{Exception}{NewLine}",
                                formatProvider: CultureInfo.InvariantCulture)
                            .Filter
                            .ByIncludingOnly(Matching.FromSource("Duende.IdentityServer.Diagnostics.Summary"));
                    }).Enrich.FromLogContext().ReadFrom.Configuration(ctx.Configuration);
                }
            });
            return builder;
        }

        public static WebApplication ConfigureServices(this WebApplicationBuilder builder)
        {
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("BrowserClients", policy =>
                {
                    policy
                        .WithOrigins(
                            "https://localhost:7048",  // Development Blazor WebAssembly app
                            "https://app-iw5-2025-team-247112-web-g4era9cebhcqadad.swedencentral-01.azurewebsites.net"  // Production frontend
                        )
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowCredentials()
                        .SetIsOriginAllowedToAllowWildcardSubdomains();
                });
            });


            // uncomment if you want to add a UI
            builder.Services.AddRazorPages();

            builder.Services.AddIdentityServer()
                .AddInMemoryIdentityResources(Config.IdentityResources)
                .AddInMemoryApiResources(Config.ApiResources)  // ✅ ADD THIS LINE
                .AddInMemoryApiScopes(Config.ApiScopes)
                .AddInMemoryClients(Config.Clients)
                .AddResourceOwnerValidator<ResourceOwnerPasswordValidator>()
                .AddProfileService<LocalAppUserProfileService>()
                .AddLicenseSummary();

            return builder.Build();
        }

        public static WebApplication ConfigurePipeline(this WebApplication app)
        {
            app.UseSerilogRequestLogging();

            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.Use(async (context, next) =>
            {
                context.Response.Headers.Append("Access-Control-Allow-Private-Network", "true");
                await next();
            });

            // ✅ USE CORS MIDDLEWARE BEFORE ROUTING
            app.UseCors("BrowserClients");

            // uncomment if you want to add a UI
            app.UseStaticFiles();
            app.UseRouting();

            app.UseIdentityServer();

            // uncomment if you want to add a UI
            app.UseAuthorization();
            app.MapRazorPages().RequireAuthorization();

            return app;
        }

        public static async Task<IHost> InitializeRolesAsync(this IHost host)
        {
            using (var scope = host.Services.CreateScope())
            {
                var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<AppRoleEntity>>();

                // Create default roles if they don't exist
                string[] roleNames = { "admin", "user" };
                foreach (var roleName in roleNames)
                {
                    var roleExist = await roleManager.RoleExistsAsync(roleName);
                    if (!roleExist)
                    {
                        await roleManager.CreateAsync(new AppRoleEntity { Name = roleName });
                    }
                }
            }

            return host;
        }
    }
}
