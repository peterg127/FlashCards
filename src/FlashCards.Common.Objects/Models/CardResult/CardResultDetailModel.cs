using FlashCards.Common.Objects.Models.Card;
using FlashCards.Common.Objects.Models.Lecture;
using FlashCards.Common.Objects.Models.User;

namespace FlashCards.Common.Objects.Models.CardResult;

public record CardResultDetailModel : IWithId
{
    public required Guid Id { get; set; }
    public DateTime AnsweredAt { get; set; }

    public required Guid CardId { get; set; }
    public CardListModel? Card { get; set; }       

    public required Guid LectureId { get; set; }
    public LectureDetailModel? Lecture { get; set; } 

    public required Guid UserId { get; set; }
    public UserListModel? User { get; set; }     
}