using FlashCards.Common.Objects.Models.CardCollection;
using FlashCards.Common.Objects.Models.CardResult;
using FlashCards.Common.Objects.Models.User;

namespace FlashCards.Common.Objects.Models.Lecture;

public record LectureDetailModel : IWithId
{
    public required Guid Id { get; set; }
    public bool IsCompleted { get; set; }
    public Guid CardCollectionId { get; set; }
    public CardCollectionListModel? CardCollection { get; set; }
    public Guid UserId { get; set; }
    public UserListModel? User { get; set; }
    public ICollection<CardResultListModel>? CardResults { get; set; }
}