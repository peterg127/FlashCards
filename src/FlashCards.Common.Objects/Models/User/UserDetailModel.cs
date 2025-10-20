using FlashCards.Common.Objects.Models.CardCollection;
using FlashCards.Common.Objects.Models.Lecture;

namespace FlashCards.Common.Objects.Models.User;

public record UserDetailModel : IWithId
{
    public required Guid Id { get; set; }
    public required string GivenName { get; set; }
    public required string Surname { get; set; }
    public string? PhotoUrl { get; set; }
    public required string Role { get; set; }
    public IList<CardCollectionListModel> CreatedCollections { get; set; } = [];
    public IList<LectureListModel> AttendedLectures { get; set; } = [];
}