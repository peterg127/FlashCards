using FlashCards.Api.DAL.Entities;
using FlashCards.Common.Objects.FilterObjects;

namespace FlashCards.Api.DAL.Repositories.Interfaces;

public interface ILectureRepository : IRepository<LectureEntity>
{
    public IQueryable<LectureEntity> GetLecturesFilteredQuery(LectureFilter filter, bool tracking = false);
}