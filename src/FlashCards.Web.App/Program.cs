using FlashCards.Common.Options;
using FlashCards.Web.App;
using FlashCards.Web.BL.Extensions;
using FlashCards.Web.BL.Installers;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Authentication;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using System.Security.Claims;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Configuration.AddJsonFile("appsettings.json");
var apiBaseUrl = builder.Configuration.GetValue<string>("ApiBaseUrl");

var identityOptions = builder.Configuration.GetSection(nameof(IdentityOptions)).Get<IdentityOptions>();
if (identityOptions is null)
{
    throw new ArgumentNullException("Failed to load IdentityOptions from configuration.");
}

builder.Services.Configure<IdentityOptions>(builder.Configuration.GetSection(nameof(IdentityOptions)));

builder.Services.AddOidcAuthentication(options =>
{
    builder.Configuration.Bind(nameof(IdentityOptions), options.ProviderOptions);

    // Map the 'role' claim from JWT to ClaimTypes.Role for authorization
    options.UserOptions.RoleClaim = "role";
});

// Add cascading authentication state for AuthorizeView components
builder.Services.AddCascadingAuthenticationState();

builder.Services.AddScoped(sp =>
{
    var handler = sp.GetRequiredService<BaseAddressAuthorizationMessageHandler>();
    handler.ConfigureHandler(
        authorizedUrls: new[] { apiBaseUrl.TrimEnd('/') },
        scopes: identityOptions.DefaultScopes);
    return handler;
});

// named client that automatically attaches access token
builder.Services.AddHttpClient("API", client => client.BaseAddress = new Uri(apiBaseUrl))
    .AddHttpMessageHandler<BaseAddressAuthorizationMessageHandler>();

// default HttpClient uses authorized API client
builder.Services.AddScoped(sp => sp.GetRequiredService<IHttpClientFactory>().CreateClient("API"));

// register BL services (installer will resolve IHttpClientFactory)
builder.Services.AddInstaller<WebBLInstaller>(identityOptions, apiBaseUrl);

await builder.Build().RunAsync();
