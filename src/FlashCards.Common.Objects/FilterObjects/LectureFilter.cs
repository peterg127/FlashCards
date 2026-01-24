using FlashCards.Common.Objects.FilterObjects.Interfaces;

namespace FlashCards.Common.Objects.FilterObjects;

public sealed class LectureFilter : IFilterObject
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public bool Ascending { get; set; } = true;
    public List<string>? SortFields { get; set; }

    public bool WithCardsInCardCollection { get; set; } = false;

    // Filters
    public bool? IsCompleted { get; set; }
    public DateTimeOffset? StartedAtFrom { get; set; }
    public DateTimeOffset? StartedAtTo { get; set; }
    public string? CardCollectionTitle { get; set; }
}