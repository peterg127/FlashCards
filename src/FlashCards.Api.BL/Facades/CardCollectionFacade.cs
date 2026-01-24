using FlashCards.Api.BL.Facades.Interfaces;
using FlashCards.Api.BL.Mappers;
using FlashCards.Api.DAL.Entities;
using FlashCards.Api.DAL.Repositories.Extensions;
using FlashCards.Api.DAL.Repositories.Interfaces;
using FlashCards.Common.Objects.FilterObjects;
using FlashCards.Common.Objects.Models.CardCollection;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace FlashCards.Api.BL.Facades;

public class CardCollectionFacade(ICardCollectionRepository cardCollectionRepository, ICardRepository cardRepository) 
    : FacadeBase<ICardCollectionRepository, CardCollectionEntity>(cardCollectionRepository), 
        ICardCollectionFacade
{
    private readonly ICardCollectionRepository _cardCollectionRepository = cardCollectionRepository;

    public Task<List<CardCollectionListModel>> GetAllAsync(CardCollectionFilter filter, Guid creatorId, bool tracking = false)
    {
        var query = _cardCollectionRepository
            .GetCardCollectionFilteredQuery(filter, tracking)
            .ApplyPagination(filter)
            .ProjectToListModel(creatorId);
        return query.ToListAsync();
    }

    public async Task<CardCollectionDetailModel?> GetByIdAsync(Guid id)
    {
        var entity = await _cardCollectionRepository.GetByIdWithDetailsAsync(id);
        return entity?.MapToDetailModel();
    }

    public async Task<int> GetCountAsync(CardCollectionFilter filter, bool tracking = false)
        => await _cardCollectionRepository
            .GetCardCollectionFilteredQuery(filter, tracking)
            .CountAsync()
            .ConfigureAwait(false);

    public async Task<CardCollectionDetailModel> CreateAsync(CardCollectionCreateModel model, Guid creatorId)
    {

        var entity = model.MapToEntity(creatorId);

        var createdEntity = await _cardCollectionRepository.InsertAsync(entity);

        return createdEntity.MapToDetailModel();
    }

    public async Task<CardCollectionDetailModel?> UpdateAsync(CardCollectionUpdateModel model, Guid creatorId, IList<string> userRoles)
    {
        await ThrowIfWrongOwnerAndNotAdmin(model.Id, userRoles, creatorId);

        var entity = await _cardCollectionRepository.GetByIdAsync(model.Id);
        if (entity is null)
        {
            return null;
        }

        model.MapToEntity(entity);

        var updatedEntity = await _cardCollectionRepository.UpdateAsync(entity);

        return updatedEntity.MapToDetailModel();
    }

    public async Task<bool> DeleteAsync(Guid id, Guid creatorId, IList<string> userRoles)
    {
        await ThrowIfWrongOwnerAndNotAdmin(id, userRoles, creatorId);

        var exists = await _cardCollectionRepository.ExistsAsync(id);
        if (!exists)
            return false;

        await _cardCollectionRepository.DeleteAsync(id);
        return true;
    }

    public async Task<bool> ExistsAsync(Guid id)
        => await _cardCollectionRepository.ExistsAsync(id);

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
        var query = _cardCollectionRepository.SearchQuery(predicate);
        return await query.ProjectToListModel(Guid.Empty).ToListAsync();
    }

    public async Task<CardCollectionDetailModel?> AddCardToCardCollection(Guid cardId, Guid cardCollectionId, Guid creatorId, IList<string> userRoles)
    {
        // Get the card to verify it exists
        var cardEntity = await cardRepository.GetByIdAsync(cardId);
        if (cardEntity is null)
            throw new ArgumentException($"Card with ID '{cardId}' not found.");

        // Get the current collection to check permissions
        var currentCollection = await _cardCollectionRepository.GetByIdAsync(cardEntity.CardCollectionId);
        if (currentCollection is null)
            throw new ArgumentException($"Current card collection with ID '{cardEntity.CardCollectionId}' not found.");

        // Check if user is authorized to remove card from current collection
        if (currentCollection.CreatorId != creatorId && !userRoles.Contains("admin"))
        {
            throw new UnauthorizedAccessException("Only the creator of the current collection or admin can move cards out.");
        }

        // Get the target collection to verify it exists
        var targetCollection = await _cardCollectionRepository.GetByIdAsync(cardCollectionId);
        if (targetCollection is null)
            throw new ArgumentException($"Target card collection with ID '{cardCollectionId}' not found.");

        // Check if user is authorized to add card to target collection
        if (targetCollection.CreatorId != creatorId && !userRoles.Contains("admin"))
        {
            throw new UnauthorizedAccessException("Only the creator of the target collection or admin can add cards.");
        }

        // If card is already in the target collection, just return it
        if (cardEntity.CardCollectionId == cardCollectionId)
            return await GetByIdAsync(cardCollectionId);

        // Move the card to the target collection
        cardEntity.CardCollectionId = cardCollectionId;
        await cardRepository.UpdateAsync(cardEntity);
            
        return await GetByIdAsync(cardCollectionId);
    }
}
