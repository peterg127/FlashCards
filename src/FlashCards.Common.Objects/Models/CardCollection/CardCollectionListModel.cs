using FlashCards.Common.Objects.Models.User;

namespace FlashCards.Common.Objects.Models.CardCollection;

public record CardCollectionListModel : IWithId
{
    public required Guid Id { get; set; }
    public required string Title { get; set; }
    public required DateTime CardsStartTime { get; set; }
    public required DateTime CardsEndTime { get; set; }
    public required Guid CreatorId { get; set; }
    public CreatorModel? Creator { get; set; }
    public bool IsCompleted { get; set; }
}