using FlashCards.Api.DAL.Entities;
using FlashCards.Api.DAL.Mappers.Interfaces;
using Riok.Mapperly.Abstractions;

namespace FlashCards.Api.DAL.Mappers;

[Mapper]
public partial class UserLessonResultMapper : IEntityMapper<UserLessonResultEntity>
{
    [MapperIgnoreSource(nameof(UserLessonResultEntity.Id))]
    [MapperIgnoreTarget(nameof(UserLessonResultEntity.Id))]
    [MapperIgnoreSource(nameof(UserLessonResultEntity.User))]
    [MapperIgnoreTarget(nameof(UserLessonResultEntity.User))]
    [MapperIgnoreSource(nameof(UserLessonResultEntity.CardCollection))]
    [MapperIgnoreTarget(nameof(UserLessonResultEntity.CardCollection))]
    [MapperIgnoreSource(nameof(UserLessonResultEntity.CardResults))]
    [MapperIgnoreTarget(nameof(UserLessonResultEntity.CardResults))]
    public partial void MapToExistingEntity(UserLessonResultEntity source, UserLessonResultEntity target);
}