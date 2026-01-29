using FlashCards.Common.Installers;
using Microsoft.Extensions.DependencyInjection;

namespace FlashCards.IdentityProvider.DAL.Extensions;

public static class ServiceCollectionExtensions
{
    public static void AddInstaller<TInstaller>(this IServiceCollection services, string connectionString)
        where TInstaller : IInstaller
    {
        var installer = (TInstaller)Activator.CreateInstance(typeof(TInstaller), connectionString)!;
        installer.Install(services);
    }
}