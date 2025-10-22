using FlashCards.Api.BL.Mappers;
using FlashCards.Api.DAL.Repositories;
using FlashCards.Common.Objects.FilterObjects;
using FlashCards.Common.Objects.Models.CardCollection;
using FlashCards.Common.Objects.Models.User;
using Microsoft.EntityFrameworkCore;

namespace FlashCards.Api.BL.Facades;

public class CardCollectionFacade : ICardCollectionFacade
{
    private readonly CardCollectionMapper mapper;
    private readonly CardCollectionRepository cardCollectionRepository;

    public CardCollectionFacade(CardCollectionMapper mapper, CardCollectionRepository cardCollectionRepository)
    {
        this.mapper = mapper;
        this.cardCollectionRepository = cardCollectionRepository;
    }

    public async Task<List<CardCollectionListModel>> GetAllAsync(CardCollectionFilter? filter = null)
    {
        filter.WithCreator = true;
        var query = cardCollectionRepository.GetCardCollectionFilteredQuery(filter, tracking: false);
        var entities = await query.ToListAsync();

        return mapper.ToListModels(entities);
    }

    public async Task<CardCollectionDetailModel?> GetByIdAsync(Guid id)
    {

        var entity = await cardCollectionRepository.GetByIdAsync(id);

        if (entity is null)
            return null;

        return mapper.ToDetailModel(entity);
    }

    public async Task<CardCollectionListModel> CreateAsync(CardCollectionCreateModel model)
    {
        
        var entity = mapper.ToEntity(model);
        var createdEntity = await cardCollectionRepository.InsertAsync(entity);
        return mapper.ToListModel(createdEntity);
    }

    public async Task<CardCollectionListModel?> UpdateAsync(CardCollectionUpdateModel model)
    {
        var entity = await cardCollectionRepository.GetByIdAsync(model.Id);
        if (entity is null)
            return null;

        mapper.UpdateEntity(model, entity);

        var updatedEntity = await cardCollectionRepository.UpdateAsync(entity);
        return mapper.ToListModel(updatedEntity);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var exists = await cardCollectionRepository.ExistsAsync(id);
        if (!exists)
            return false;

        await cardCollectionRepository.DeleteAsync(id);
        return true;
    }
}
