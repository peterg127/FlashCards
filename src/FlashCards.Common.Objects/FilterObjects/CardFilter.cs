using FlashCards.Common.Objects.FilterObjects.Interfaces;

namespace FlashCards.Common.Objects.FilterObjects;

public sealed class CardFilter : IFilterObject
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public bool Ascending { get; set; } = true;
    public List<string>? SortFields { get; set; }

    public bool WithCardResult { get; set; } = false;
    public bool WithCardCollections { get; set; } = false;

    // Filters
    public string? QuestionTitle { get; set; }
    public string? Description { get; set; }
    public Guid? CardCollectionId { get; set; }
}