using FlashCards.Common.Objects.Models.Card;
using FlashCards.Common.Objects.Models.Lecture;
using FlashCards.Common.Objects.Models.User;

namespace FlashCards.Common.Objects.Models.CardCollection;

public record CardCollectionDetailModel : IWithId
{
    public required Guid Id { get; set; }
    public required string Title { get; set; }
    public string? Description { get; set; }

    public required DateTime CardsStartTime { get; set; }
    public required DateTime CardsEndTime { get; set; }

    public required Guid CreatorId { get; set; }
    public UserListModel? Creator { get; set; }

    public IList<CardListModel> Cards { get; set; } = [];
    public IList<LectureListModel> Lectures { get; set; } = [];
}
