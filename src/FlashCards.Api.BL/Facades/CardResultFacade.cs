using FlashCards.Api.BL.Facades.Interfaces;
using FlashCards.Api.BL.Mappers;
using FlashCards.Api.DAL.Repositories;
using FlashCards.Api.DAL.Repositories.Interfaces;
using FlashCards.Common.Objects.Models.CardResult;

namespace FlashCards.Api.BL.Facades;

public class CardResultFacade(ICardResultRepository cardResultRepository) : ICardResultFacade
{
    public async Task<bool> CreateAsync(CardResultCreateModel model)
    {
        var entity = model.MapToItemEntity();
        await cardResultRepository.InsertAsync(entity);
        
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var exists = await cardResultRepository.ExistsAsync(id);
        if (!exists)
            return false;

        await cardResultRepository.DeleteAsync(id);
        return true;
    }
}