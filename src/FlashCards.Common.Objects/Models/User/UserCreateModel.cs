namespace FlashCards.Common.Objects.Models.User;

public record UserCreateModel
{
    public required string GivenName { get; set; }
    public required string Surname { get; set; }
    public string? PhotoUrl { get; set; }
    public required string Role { get; set; }
}