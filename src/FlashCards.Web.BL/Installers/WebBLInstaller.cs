using System;
using System.Net.Http;
using FlashCards.Web.BL;
using FlashCards.Web.BL.Facades;
using Microsoft.Extensions.DependencyInjection;

namespace FlashCards.Web.BL.Installers
{
    public class WebBLInstaller
    {
        public void Install(IServiceCollection services, string apiBaseUrl)
        {
            services.AddTransient<ICardClient, CardClient>(provider =>
            {
                var client = CreateApiHttpClient(provider, apiBaseUrl);
                return new CardClient(client, apiBaseUrl);
            });
            services.AddTransient<ICardCollectionClient, CardCollectionClient>(provider =>
            {
                var client = CreateApiHttpClient(provider, apiBaseUrl);
                return new CardCollectionClient(client, apiBaseUrl);
            });

            services.AddTransient<CardFacade>();
            services.AddTransient<CardCollectionFacade>();
        }

        public HttpClient CreateApiHttpClient(IServiceProvider _, string apiBaseUrl)
        {
            return new HttpClient
            {
                BaseAddress = new Uri(apiBaseUrl)
            };
        }
    }
}