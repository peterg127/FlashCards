using FlashCards.Api.DAL.Entities;
using FlashCards.Api.DAL.Repositories;

namespace FlashCards.Api.DAL.Tests;

public interface IDatabaseFixture : IAsyncLifetime
{
    FlashCardsDbContext DbContext { get; }
    CardRepository GetCardRepository();
    CardCollectionRepository GetCardCollectionRepository();
    RepositoryBase<LectureEntity> GetLectureRepository();
    RepositoryBase<CardResultEntity> GetCardResultRepository();
    UserRepository GetUserRepository();
    IList<Guid> CardGuids { get; }
    IList<Guid> CardCollectionGuids { get; }
    IList<Guid> CardResultGuids { get; }
    IList<Guid> LectureGuids { get; }
    IList<Guid> UserGuids { get; }
}
