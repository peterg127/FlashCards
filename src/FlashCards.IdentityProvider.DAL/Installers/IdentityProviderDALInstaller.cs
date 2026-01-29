using FlashCards.Common.Installers;
using FlashCards.IdentityProvider.DAL.Entities;
using FlashCards.IdentityProvider.DAL.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FlashCards.IdentityProvider.DAL.Installers;

public class IdentityProviderDALInstaller : IInstaller
{
    private readonly string _connectionString;

    public IdentityProviderDALInstaller(string connectionString)
    {
        _connectionString = connectionString;
    }

    public void Install(IServiceCollection serviceCollection)
    {
        serviceCollection.AddDbContext<IdentityProviderDbContext>(options =>
            options.UseSqlServer(_connectionString));

        serviceCollection.AddScoped<IUserStore<AppUserEntity>, UserStore<AppUserEntity, AppRoleEntity, IdentityProviderDbContext, Guid, AppUserClaimEntity, AppUserRoleEntity, AppUserLoginEntity, AppUserTokenEntity, AppRoleClaimEntity>>();
        serviceCollection.AddScoped<IRoleStore<AppRoleEntity>, RoleStore<AppRoleEntity, IdentityProviderDbContext, Guid, AppUserRoleEntity, AppRoleClaimEntity>>();

        serviceCollection.AddTransient<IAppUserRepository, AppUserRepository>();
    }
}