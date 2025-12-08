using FlashCards.Api.DAL.Entities;
using FlashCards.Api.DAL.Mappers.Interfaces;
using FlashCards.Api.DAL.Repositories.Interfaces;
using FlashCards.Common.Objects.FilterObjects;
using Microsoft.EntityFrameworkCore;

namespace FlashCards.Api.DAL.Repositories;

public class LectureRepository(FlashCardsDbContext dbContext, IEntityMapper<LectureEntity> entityMapper)
    : RepositoryBase<LectureEntity>(dbContext, entityMapper), ILectureRepository
{
    public IQueryable<LectureEntity> GetLecturesFilteredQuery(LectureFilter filter, bool tracking = false)
    {
        var query = BuildLectureFilteredQuery(filter, tracking);

        return query;
    }

    private IQueryable<LectureEntity> BuildLectureFilteredQuery(LectureFilter filter, bool tracking)
    {
        var query = Query(tracking);

        if (filter.WithCardsInCardCollection)
        {
            query = query.Include(lecture => lecture.CardCollection)
                .ThenInclude(cardCollection => cardCollection!.Cards);
        }
        if (filter.WithCardResults)
        {
            query = query.Include(lecture => lecture.CardResults);
        }

        return query;
    }
}