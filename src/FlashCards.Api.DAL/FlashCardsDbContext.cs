using FlashCards.Api.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace FlashCards.Api.DAL;

public class FlashCardsDbContext : DbContext
{
    public DbSet<CardCollectionEntity> CardCollection => Set<CardCollectionEntity>();
    public DbSet<CardEntity> Cards => Set<CardEntity>();
    public DbSet<CardResultEntity> CardResults => Set<CardResultEntity>();
    public DbSet<CardCollectionForUserEntity> CardCollectionForUsers => Set<CardCollectionForUserEntity>();
    public DbSet<UserEntity> Users => Set<UserEntity>();

    public FlashCardsDbContext(DbContextOptions<FlashCardsDbContext> options)
        : base(options)
    {
    }
}

 