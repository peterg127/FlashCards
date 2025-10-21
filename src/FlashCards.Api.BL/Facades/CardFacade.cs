using FlashCards.Api.BL.Mappers;
using FlashCards.Api.DAL.Repositories;
using FlashCards.Common.Objects.FilterObjects;
using FlashCards.Common.Objects.Models;
using FlashCards.Common.Objects.Models.Card;
using Microsoft.EntityFrameworkCore;

namespace FlashCards.Api.BL.Facades;

public  class CardFacade: ICardFacade
{
    private readonly CardMapper mapper;
    private readonly CardRepository cardRepository;

    public CardFacade(CardMapper mapper, CardRepository cardRepository)
    {
        this.mapper = mapper;
        this.cardRepository = cardRepository;
    }
    public async Task<List<CardListModel>> GetAllAsync(CardFilter? filter = null)
    {
       // filter ??= new CardFilter();
        var query = cardRepository.GetCardsFilteredQuery(filter, tracking: false);
        var entities = await query.ToListAsync();
        return mapper.ToListModels(entities);
    }

    public async Task<CardDetailModel?> GetByIdAsync(Guid id)
    {
        var entity = await cardRepository.GetByIdAsync(id);

        if (entity is null)
            return null;

        return mapper.ToDetailModel(entity);
    }

    public async Task<CardListModel> CreateAsync(CardCreateModel model)
    {
        var entity = mapper.ToEntity(model);
        var createdEntity = await cardRepository.InsertAsync(entity);
        return mapper.ToListModel(createdEntity);
    }

    public async Task<CardListModel?> UpdateAsync(CardUpdateModel model)
    {
        var entity = await cardRepository.GetByIdAsync(model.Id);
        if (entity == null) return null;

        mapper.UpdateEntity(model, entity);

        var updatedEntity = await cardRepository.UpdateAsync(entity);
        return mapper.ToListModel(updatedEntity);
    }
    public async Task<bool> DeleteAsync(Guid id)
    {
        var exists = await cardRepository.ExistsAsync(id);
        if (!exists) return false;

        await cardRepository.DeleteAsync(id);
        return true;
    }
}