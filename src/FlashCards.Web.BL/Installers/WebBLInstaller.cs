using FlashCards.Common.Options;
using FlashCards.Web.BL;
using FlashCards.Web.BL.Facades;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System;
using System.Net.Http;
using FlashCards.Web.BL.Clients;
using FlashCards.Web.BL.MessageHandlers;

namespace FlashCards.Web.BL.Installers
{
    public class WebBLInstaller
    {
        public void Install(IServiceCollection services, IdentityOptions identityOptions, string apiBaseUrl)
        {
            // Register the CustomAuthorizationMessageHandler
            services.AddScoped<CustomAuthorizationMessageHandler>();

            AddApiClient<ICardApiClient, CardApiClient>(services, identityOptions, apiBaseUrl);
            AddApiClient<ICardCollectionApiClient, CardCollectionApiClient>(services, identityOptions, apiBaseUrl);
            AddApiClient<ILectureApiClient, LectureApiClient>(services, identityOptions, apiBaseUrl);
            AddApiClient<ICardResultApiClient, CardResultApiClient>(services, identityOptions, apiBaseUrl);
            AddApiClient<IStatisticsApiClient, StatisticsApiClient>(services, identityOptions, apiBaseUrl);
            AddApiClient<IUserApiClient, UserApiClient>(services, identityOptions, apiBaseUrl);

            // Register identity user client
            services.AddHttpClient<IIdentityUserClient, IdentityUserClient>(client =>
            {
                var identityUrl = identityOptions.Authority?.TrimEnd('/') ?? throw new ArgumentException("Authority is missing from IdentityOptions");
                client.BaseAddress = new Uri($"{identityUrl}/api/");
            })
            .AddHttpMessageHandler(serviceProvider
                => serviceProvider.GetRequiredService<CustomAuthorizationMessageHandler>()
                    .ConfigureHandler(
                        authorizedUrls: [identityOptions.Authority?.TrimEnd('/') ?? string.Empty],
                        scopes: identityOptions.DefaultScopes));

            services.AddTransient<CardFacade>();
            services.AddTransient<CardCollectionFacade>();
            services.AddTransient<LectureFacade>();
            services.AddTransient<CardResultFacade>();
            services.AddTransient<StatisticsFacade>();
            services.AddTransient<UserFacade>();
        }

        private void AddApiClient<TInterface, TImplementation>(
            IServiceCollection serviceCollection,
            IdentityOptions identityOptions,
            string apiBaseUrl)
            where TInterface : class, IApiClient
            where TImplementation : class, TInterface
        {
            var httpClient = serviceCollection.AddHttpClient<TInterface, TImplementation>(client =>
            {
                client.BaseAddress = new Uri(apiBaseUrl);
            });
            httpClient.AddHttpMessageHandler(serviceProvider
                => serviceProvider.GetRequiredService<CustomAuthorizationMessageHandler>()
                    .ConfigureHandler(
                        authorizedUrls: [apiBaseUrl],
                        scopes: identityOptions.DefaultScopes));
            
        }
    }
}