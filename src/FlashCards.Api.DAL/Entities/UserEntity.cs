using FlashCards.Api.DAL.Entities.Interfaces;

namespace FlashCards.Api.DAL.Entities;

public record UserEntity : IEntity
{
    public Guid Id { get; set; }
    public required string GivenName { get; set; }
    public required string Surname { get; set; }
    public string? PhotoUrl { get; set; } 
    public required string Role { get; set; }
    public ICollection<CardResultEntity> CardResults { get; init; } = [];
    public ICollection<CardCollectionForUserEntity> CardCollections { get; init; } = [];
    public ICollection<UserLessonResultsEntity> LessonResults { get; init; } = [];
}