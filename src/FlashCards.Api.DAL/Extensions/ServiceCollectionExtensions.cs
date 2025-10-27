using Microsoft.Extensions.DependencyInjection;
using System;
using FlashCards.Api.DAL.Installers;

namespace FlashCards.Api.DAL.Extensions;

public static class ServiceCollectionExtensions
{
    public static void AddInstaller<TInstaller>(this IServiceCollection services, string connectionString)
        where TInstaller : IInstaller
    {
        // Create the installer using constructor with parameter
        var installer = (TInstaller)Activator.CreateInstance(typeof(TInstaller), connectionString)!;
        installer.Install(services);
    }
}