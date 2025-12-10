using FlashCards.Api.BL.Facades.Interfaces;
using FlashCards.Api.BL.Mappers;
using FlashCards.Api.DAL.Entities;
using FlashCards.Api.DAL.Repositories.Extensions;
using FlashCards.Api.DAL.Repositories.Interfaces;
using FlashCards.Common;
using FlashCards.Common.Objects.FilterObjects;
using FlashCards.Common.Objects.Models.CardCollection;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace FlashCards.Api.BL.Facades;

public class CardCollectionFacade(ICardCollectionRepository cardCollectionRepository, ICardRepository cardRepository) : ICardCollectionFacade
{
    public Task<List<CardCollectionListModel>> GetAllAsync(CardCollectionFilter filter, Guid userId, bool tracking = false)
    {
        var query = cardCollectionRepository
            .GetCardCollectionFilteredQuery(filter, tracking)
            .ApplyPagination(filter)
            .ProjectToListModel(userId);
        return query.ToListAsync();
    }

    public async Task<CardCollectionDetailModel?> GetByIdAsync(Guid id)
    {
        var entity = await cardCollectionRepository.GetByIdAsync(id);
        return entity?.MapToDetailModel();
    }

    public async Task<int> GetCountAsync(CardCollectionFilter filter, bool tracking = false)
        => await cardCollectionRepository
            .GetCardCollectionFilteredQuery(filter, tracking)
            .CountAsync()
            .ConfigureAwait(false);

    public async Task<CardCollectionDetailModel> CreateAsync(CardCollectionCreateModel model, Guid userId)
    {

        var entity = model.MapToEntity(userId);

        var createdEntity = await cardCollectionRepository.InsertAsync(entity);

        return createdEntity.MapToDetailModel();
    }

    public async Task<CardCollectionDetailModel?> UpdateAsync(CardCollectionUpdateModel model)
    {
        if (!await cardCollectionRepository.ExistsAsync(model.Id)) return null;

        var entity = model.MapToEntity();
        var updatedEntity = await cardCollectionRepository.UpdateAsync(entity);

        return updatedEntity.MapToDetailModel();
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var exists = await cardCollectionRepository.ExistsAsync(id);
        if (!exists)
            return false;

        await cardCollectionRepository.DeleteAsync(id);
        return true;
    }

    public async Task<bool> ExistsAsync(Guid id)
        => await cardCollectionRepository.ExistsAsync(id);

    public async Task<List<CardCollectionListModel>> FindByTitleAsync(string titlePart)
        => await SearchInternalAsync(c =>
            EF.Functions.Like(c.Title, "%" + titlePart + "%"));

    public async Task<List<CardCollectionListModel>> FindByCreatorNameAsync(string namePart)
        => await SearchInternalAsync(c =>
            c.Creator != null &&
            (
                EF.Functions.Like(c.Creator.GivenName, "%" + namePart + "%") ||
                EF.Functions.Like(c.Creator.Surname, "%" + namePart + "%")
            ));

    private async Task<List<CardCollectionListModel>> SearchInternalAsync(Expression<Func<CardCollectionEntity, bool>> predicate)
    {
        var query = cardCollectionRepository.SearchQuery(predicate);
        return await query.ProjectToListModel(Guid.Empty).ToListAsync();
    }

    public async Task<CardCollectionDetailModel?> AddCardToCardCollection(Guid cardId, Guid cardCollectionId, Guid userId)
    {
        if (!await cardCollectionRepository.ExistsAsync(cardCollectionId)) return null;

        var cardEntity = await cardRepository.GetByIdAsync(cardId);
        if (cardEntity is null) return null;

        if (cardEntity.CardCollectionId == cardCollectionId)
            return await GetByIdAsync(cardCollectionId);

        cardEntity.CardCollectionId = cardCollectionId;
        await cardRepository.UpdateAsync(cardEntity);
            
        return await GetByIdAsync(cardCollectionId);
    }

    private async Task ThrowIfWrongOwnerAndNotAdmin(Guid? id, IList<string>? userRoles, string? creatorId)
    {
        if (id is not null
            && userRoles is not null
            && !userRoles.Contains(UserRoles.Admin)
            && creatorId is not null)
        {
            var entity = await cardCollectionRepository.GetByIdAsync(id.Value);
            if (entity != null && entity.CreatorId.ToString() != creatorId)
            {
                throw new UnauthorizedAccessException();
            }
        }
    }
}
