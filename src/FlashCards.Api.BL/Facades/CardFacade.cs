using FlashCards.Api.BL.Facades.Interfaces;
using FlashCards.Api.BL.Mappers;
using FlashCards.Api.DAL.Repositories.Extensions;
using FlashCards.Api.DAL.Repositories.Interfaces;
using FlashCards.Common.Objects.FilterObjects;
using FlashCards.Common.Objects.Models.Card;
using Microsoft.EntityFrameworkCore;

namespace FlashCards.Api.BL.Facades;

public class CardFacade(ICardRepository cardRepository) : ICardFacade
{
    public Task<List<CardListModel>> GetAllAsync(CardFilter filter, bool tracking = false)
    {
        var query = cardRepository
            .GetCardsFilteredQuery(filter, tracking)
            .ApplyPagination(filter)
            .ProjectToListModel();
        return query.ToListAsync();
    }


    public async Task<CardDetailModel?> GetByIdAsync(Guid id, bool tracking = false)
    {
        var entity = await cardRepository.GetByIdAsync(id);
        return entity?.MapToDetailModel();
    }

    public async Task<int> GetCountAsync(CardFilter filter, bool tracking = false)
        => await cardRepository
            .GetCardsFilteredQuery(filter, tracking)
            .CountAsync()
            .ConfigureAwait(false);
    public async Task<CardDetailModel> CreateAsync(CardCreateModel model)
    {
        var entity = model.MapToEntity();
        var createdEntity = await cardRepository.InsertAsync(entity);
        return createdEntity.MapToDetailModel();
    }

    public async Task<CardDetailModel?> UpdateAsync(CardUpdateModel model)
    {
        if (!await cardRepository.ExistsAsync(model.Id)) return null;
        var entity = model.MapToEntity();
        var updatedEntity = await cardRepository.UpdateAsync(entity);
        return updatedEntity.MapToDetailModel();
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var exists = await cardRepository.ExistsAsync(id);
        if (!exists) return false;

        await cardRepository.DeleteAsync(id);
        return true;
    }
    
    public async Task<bool> ExistsAsync(Guid id)
        => await cardRepository.ExistsAsync(id);
}