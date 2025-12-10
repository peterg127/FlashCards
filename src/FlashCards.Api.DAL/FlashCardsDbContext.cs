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

        // USER → LECTURES
        modelBuilder.Entity<LectureEntity>()
            .HasOne(l => l.User)
            .WithMany(u => u.AttendedLectures)
            .HasForeignKey(l => l.CreatorId)
            .OnDelete(DeleteBehavior.Cascade);

        // LECTURE → CARD RESULTS
        modelBuilder.Entity<CardResultEntity>()
            .HasOne(cr => cr.Lecture)
            .WithMany()
            .HasForeignKey(cr => cr.LectureId)
            .OnDelete(DeleteBehavior.Cascade);

        // CARD -> CARD RESULTS 
        modelBuilder.Entity<CardResultEntity>()
            .HasOne(cr => cr.Card)
            .WithMany(c => c.CardResults)
            .HasForeignKey(cr => cr.CardId)
            .OnDelete(DeleteBehavior.Restrict);

        // CARD COLLECTION → CARDS 
        modelBuilder.Entity<CardEntity>()
            .HasOne(c => c.CardCollection)
            .WithMany(cc => cc.Cards)
            .HasForeignKey(c => c.CardCollectionId)
            .OnDelete(DeleteBehavior.Cascade);

        // CARD COLLECTION → LECTURES
        modelBuilder.Entity<LectureEntity>()
            .HasOne(l => l.CardCollection)
            .WithMany(cc => cc.Lectures)
            .HasForeignKey(l => l.CardCollectionId)
            .OnDelete(DeleteBehavior.Cascade);

        // USER → CREATED COLLECTIONS
        modelBuilder.Entity<CardCollectionEntity>()
            .HasOne(cc => cc.Creator)
            .WithMany(u => u.CreatedCollections)
            .HasForeignKey(cc => cc.CreatorId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
