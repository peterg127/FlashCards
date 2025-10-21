using FlashCards.Common.Objects.Models.CardCollection;

namespace FlashCards.Common.Objects.Models.Lecture;

public record LectureListModel : IWithId
{
    public required Guid Id { get; set; }
    public bool IsCompleted { get; set; }
    public Guid CardCollectionId { get; set; }
    public CardCollectionListModel? CardCollection { get; set; }
}
