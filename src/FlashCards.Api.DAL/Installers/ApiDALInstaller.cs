using FlashCards.Api.DAL.Entities;
using FlashCards.Api.DAL.Mappers;
using FlashCards.Api.DAL.Mappers.Interfaces;
using FlashCards.Api.DAL.Repositories;
using FlashCards.Api.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FlashCards.Api.DAL.Installers;

public class ApiDALInstaller : IInstaller
{
    private readonly string _connectionString;

    public ApiDALInstaller(string connectionString)
    {
        _connectionString = connectionString;
    }

    public void Install(IServiceCollection serviceCollection)
    {
        serviceCollection.AddScoped<IEntityMapper<CardEntity>, FlashCards.Api.DAL.Mappers.CardEntityMapper>();
        serviceCollection.AddScoped<IEntityMapper<UserEntity>, FlashCards.Api.DAL.Mappers.UserEntityMapper>();
        serviceCollection.AddScoped<IEntityMapper<CardCollectionEntity>, FlashCards.Api.DAL.Mappers.CardCollectionEntityMapper>();
        serviceCollection.AddScoped<IEntityMapper<CardResultEntity>, FlashCards.Api.DAL.Mappers.CardResultMapper>();
        serviceCollection.AddDbContext<FlashCardsDbContext>(options =>
            options.UseSqlServer(_connectionString));

        serviceCollection.Scan(selector =>
            selector.FromAssemblyOf<ApiDALInstaller>()
                .AddClasses(classes => classes.Where(type =>
                    type.GetInterfaces().Any(i =>
                        i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IRepository<>))))
                .AsSelf()
                .AsImplementedInterfaces()
                .WithScopedLifetime());
    }
}