using FlashCards.Api.DAL.Entities;
using FlashCards.Common.Objects.FilterObjects;
using FlashCards.Common.Objects.Models.CardCollection;
using System.Linq.Expressions;

namespace FlashCards.Api.BL.Facades.Interfaces;

public interface ICardCollectionFacade
{
    //Task<List<CardCollectionListModel>> GetAllAsync(CardCollectionFilter filter);

    //Task<CardCollectionDetailModel?> GetByIdAsync(Guid id);
    Task<CardCollectionDetailModel> CreateAsync(CardCollectionCreateModel model);
    Task<CardCollectionDetailModel?> UpdateAsync(CardCollectionUpdateModel model);
    Task<bool> DeleteAsync(Guid id);
    Task<bool> ExistsAsync(Guid id);
    Task<List<CardCollectionListModel>> FindByTitleAsync(string titleFragment);
}