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
    options.UserOptions.RoleClaim = "role";
    options.ProviderOptions.Authority = "https://localhost:5001";
});

builder.Services.AddCascadingAuthenticationState();

builder.Services.AddHttpClient("API", client => client.BaseAddress = new Uri(apiBaseUrl))
    .AddHttpMessageHandler<BaseAddressAuthorizationMessageHandler>();

builder.Services.AddScoped(sp => sp.GetRequiredService<IHttpClientFactory>().CreateClient("API"));

builder.Services.AddInstaller<WebBLInstaller>(identityOptions, apiBaseUrl);

await builder.Build().RunAsync();
