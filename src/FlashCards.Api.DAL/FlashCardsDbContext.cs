using FlashCards.Api.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace FlashCards.Api.DAL;

public class FlashCardsDbContext : DbContext
{
    public DbSet<CardCollectionEntity> CardCollection => Set<CardCollectionEntity>();
    public DbSet<CardEntity> Cards => Set<CardEntity>();
    public DbSet<CardResultEntity> CardResults => Set<CardResultEntity>();
    public DbSet<LectureEntity> Lectures => Set<LectureEntity>();
    public DbSet<UserEntity> Users => Set<UserEntity>();

    public FlashCardsDbContext(DbContextOptions<FlashCardsDbContext> options)
        : base(options)
    {

    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<LectureEntity>()
            .HasOne(l => l.User)
            .WithMany(u => u.AttendedLectures)
            .HasForeignKey(l => l.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<CardResultEntity>()
            .HasOne(cr => cr.Lecture)
            .WithMany(l => l.CardResults)
            .HasForeignKey(cr => cr.LectureId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<CardResultEntity>()
            .HasOne(cr => cr.User)
            .WithMany(u => u.CardResults)
            .HasForeignKey(cr => cr.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }

}


