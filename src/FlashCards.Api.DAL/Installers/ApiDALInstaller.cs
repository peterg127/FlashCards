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
        serviceCollection.AddScoped<IEntityMapper<CardEntity>, CardEntityMapper>();
        serviceCollection.AddScoped<IEntityMapper<UserEntity>, UserEntityMapper>();
        serviceCollection.AddScoped<IEntityMapper<CardCollectionEntity>, CardCollectionEntityMapper>();
        serviceCollection.AddScoped<IEntityMapper<CardResultEntity>, CardResultMapper>();
        serviceCollection.AddScoped<IEntityMapper<LectureEntity>, LectureEntityMapper>();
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