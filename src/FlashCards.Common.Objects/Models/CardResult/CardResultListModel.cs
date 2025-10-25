using FlashCards.Common.Objects.Models.Card;
using FlashCards.Common.Objects.Models.User;

namespace FlashCards.Common.Objects.Models.CardResult;

public record CardResultListModel : IWithId
{
    public required Guid Id { get; set; }
    public CardListModel? Card { get; set; }
    public DateTime AnsweredAt { get; set; }
}