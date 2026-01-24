using FlashCards.Api.BL.Facades.Interfaces;
using FlashCards.Api.BL.Mappers;
using FlashCards.Api.DAL.Entities;
using FlashCards.Api.DAL.Repositories.Extensions;
using FlashCards.Api.DAL.Repositories.Interfaces;
using FlashCards.Common.Objects.FilterObjects;
using FlashCards.Common.Objects.Models.Card;
using Microsoft.EntityFrameworkCore;

namespace FlashCards.Api.BL.Facades;

public class CardFacade(ICardRepository cardRepository, ICardCollectionRepository cardCollectionRepository) 
    : FacadeBase<ICardRepository, CardEntity>(cardRepository),
    ICardFacade
{
    private readonly ICardRepository _cardRepository = cardRepository;
    private readonly ICardCollectionRepository _cardCollectionRepository = cardCollectionRepository;

    public Task<List<CardListModel>> GetAllAsync(CardFilter filter, bool tracking = false)
    {
        var query = _cardRepository
            .GetCardsFilteredQuery(filter, tracking)
            .ApplyPagination(filter)
            .ProjectToListModel();
        return query.ToListAsync();
    }

    public async Task<CardDetailModel?> GetByIdAsync(Guid id, bool tracking = false)
    {
        var entity = await _cardRepository.GetByIdWithDetailsAsync(id);
        return entity?.MapToDetailModel();
    }

    public async Task<int> GetCountAsync(CardFilter filter, bool tracking = false)
        => await _cardRepository
            .GetCardsFilteredQuery(filter, tracking)
            .CountAsync()
            .ConfigureAwait(false);
    
    public async Task<CardDetailModel> CreateAsync(CardCreateModel model, Guid creatorId, IList<string> userRoles)
    {
        // Verify the user is the creator of the collection
        var collection = await _cardCollectionRepository.GetByIdAsync(model.CardCollectionId);
        if (collection is null)
        {
            throw new ArgumentException($"Card collection with ID '{model.CardCollectionId}' not found.");
        }

        if (collection.CreatorId != creatorId && !userRoles.Contains("admin"))
        {
            throw new UnauthorizedAccessException("Only the creator of the collection or admin can add cards.");
        }

        var entity = model.MapToEntity(creatorId);
        var createdEntity = await _cardRepository.InsertAsync(entity);
        return createdEntity.MapToDetailModel();
    }

    public async Task<CardDetailModel?> UpdateAsync(CardUpdateModel model, Guid creatorId, IList<string> userRoles)
    {
        // Get the card to check its collection
        var card = await _cardRepository.GetByIdAsync(model.Id);
        if (card is null)
            return null;

        // Get the collection to check permissions
        var collection = await _cardCollectionRepository.GetByIdAsync(card.CardCollectionId);
        if (collection is null)
        {
            throw new ArgumentException($"Card collection with ID '{card.CardCollectionId}' not found.");
        }

        if (collection.CreatorId != creatorId && !userRoles.Contains("admin"))
        {
            throw new UnauthorizedAccessException("Only the creator of the collection or admin can edit cards.");
        }

        model.MapToEntity(card);

        var updatedEntity = await _cardRepository.UpdateAsync(card);

        return updatedEntity.MapToDetailModel();
    }

    public async Task<bool> DeleteAsync(Guid id, Guid creatorId, IList<string> userRoles)
    {
        await ThrowIfWrongOwnerAndNotAdmin(id, userRoles, creatorId);

        var exists = await _cardRepository.ExistsAsync(id);
        if (!exists) 
            return false;

        await _cardRepository.DeleteAsync(id);
        return true;
    }
    
    public async Task<bool> ExistsAsync(Guid id)
        => await _cardRepository.ExistsAsync(id);
}