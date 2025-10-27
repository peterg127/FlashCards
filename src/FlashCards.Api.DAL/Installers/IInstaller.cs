using Microsoft.Extensions.DependencyInjection;


namespace FlashCards.Api.DAL.Installers;

public interface IInstaller
{
    void Install(IServiceCollection serviceCollection);
}