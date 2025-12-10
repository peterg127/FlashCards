using Microsoft.Extensions.DependencyInjection;

namespace FlashCards.Common.Installers
{
    public interface IInstaller
    {
        void Install(IServiceCollection serviceCollection);
    }
}