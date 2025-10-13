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
    public DbSet<UserLessonResultEntity> UserLessonResults => Set<UserLessonResultEntity>();

    public FlashCardsDbContext(DbContextOptions<FlashCardsDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<CardResultEntity>()
            .HasOne(cr => cr.UserLessonResult)
            .WithMany(ulr => ulr.CardResults)
            .HasForeignKey(cr => cr.UserLessonResultId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

 