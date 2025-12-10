using FlashCards.Common;

namespace FlashCards.Api.DAL.Entities.Interfaces;

public interface IEntity : IWithId
{ 
    Guid CreatorId { get; set; }
}