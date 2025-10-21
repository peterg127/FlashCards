namespace FlashCards.Common.Objects.Models.CardCollection;

public record CardCollectionUpdateModel: IWithId
{
    public required Guid Id { get; set; }
    public required string Title { get; set; }
    public string? Description { get; set; }

    public required DateTime CardsStartTime { get; set; }
    public required DateTime CardsEndTime { get; set; }

    public required Guid CreatorId { get; set; }
}