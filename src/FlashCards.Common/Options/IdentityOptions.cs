namespace FlashCards.Common.Options;

public class IdentityOptions
{
    public required string Authority { get; set; }
    public IList<string> DefaultScopes { get; set; } = [];
}