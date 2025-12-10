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

        // Delete user -> delete their lectures
        modelBuilder.Entity<LectureEntity>()
            .HasOne(l => l.User)
            .WithMany(u => u.AttendedLectures)
            .HasForeignKey(l => l.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // Delete lecture -> delete card results
        modelBuilder.Entity<CardResultEntity>()
            .HasOne(cr => cr.Lecture)
            .WithMany()
            .HasForeignKey(cr => cr.LectureId)
            .OnDelete(DeleteBehavior.Cascade);

        // CardResult -> User: prevent direct cascade
        modelBuilder.Entity<CardResultEntity>()
            .HasOne(cr => cr.User)
            .WithMany()
            .HasForeignKey(cr => cr.UserId)
            .OnDelete(DeleteBehavior.NoAction);

        // CardResult -> Card: prevent cascade if needed
        modelBuilder.Entity<CardResultEntity>()
            .HasOne(cr => cr.Card)
            .WithMany()
            .HasForeignKey(cr => cr.CardId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}


