using FlashCards.Common.Objects.Models.Card;

namespace FlashCards.Common.Objects.Models.CardResult;

public record CardResultListModel : IWithId
{
    public required Guid Id { get; set; } 
    public DateTime AnsweredAt { get; set; }
}