namespace FlashCards.Common.Objects.Models.User;

public record CreatorModel: IWithId
{
    public Guid Id { get; set; }
    public required string GivenName { get; set; }
    public required string Surname { get; set; }
    public string? PhotoUrl { get; set; }
}