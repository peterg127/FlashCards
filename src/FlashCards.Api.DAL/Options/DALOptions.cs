namespace FlashCards.Api.DAL.Options;

public record DALOptions
{
    public bool SeedDemoData { get; set; } = false;
}
