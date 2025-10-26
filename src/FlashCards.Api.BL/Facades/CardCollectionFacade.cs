using FlashCards.Api.BL.Facades.Interfaces;
using FlashCards.Api.BL.Mappers;
using FlashCards.Api.DAL.Entities;
using FlashCards.Api.DAL.Repositories;
using FlashCards.Common.Objects.Models.CardCollection;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace FlashCards.Api.BL.Facades;

public class CardCollectionFacade(CardCollectionRepository cardCollectionRepository) : ICardCollectionFacade
{
    //public async Task<List<CardCollectionListModel>> GetAllAsync(CardCollectionFilter? filter = null)
    //{
    //    filter.WithCreator = true;
    //    var query = cardCollectionRepository.GetCardCollectionFilteredQuery(filter, tracking: false);
    //    var entities = await query.ToListAsync();

    //    return mapper.ToListModels(entities);
    //}

    //public async Task<CardCollectionDetailModel?> GetByIdAsync(Guid id)
    //{

    //    var entity = await cardCollectionRepository.GetByIdAsync(id);

    //    if (entity is null)
    //        return null;

    //    return mapper.ToDetailModel(entity);
    //}

    public async Task<CardCollectionDetailModel> CreateAsync(CardCollectionCreateModel model)
    {

        var entity = model.MapToItemEntity();

        var createdEntity = await cardCollectionRepository.InsertAsync(entity);

        return createdEntity.MapToDetailModel();
    }

    public async Task<CardCollectionDetailModel?> UpdateAsync(CardCollectionUpdateModel model)
    {
        if (!await cardCollectionRepository.ExistsAsync(model.Id)) return null;

        var entity = model.MapToItemEntity();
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

    public async Task<List<CardCollectionListModel>> FindByTitleAsync(string titleFragment)
        => await SearchInternalAsync(c => EF.Functions.Like(c.Title, "%" + titleFragment + "%"));

    private async Task<List<CardCollectionListModel>> SearchInternalAsync(Expression<Func<CardCollectionEntity, bool>> predicate)
    {
        var query = cardCollectionRepository.SearchQuery(predicate);
        return await query.ProjectToListModel(Guid.Empty).ToListAsync();
    }
}
