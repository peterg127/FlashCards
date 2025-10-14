using FlashCards.Common.Objects.FilterObjects.Interfaces;

namespace FlashCards.Common.Objects.FilterObjects;

public sealed class CardCollectionFilter : IFilterObject
{
    public bool WithCards { get; set; } = false;
    public bool WithUsers { get; set; } = false;
    public bool WithLessonResults { get; set; } = false;
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public bool Ascending { get; set; } = true;
    public bool FilterAvailableCollections { get; set; } = false;
    public DateTime? FilterAvailableCollectionsFrom { get; set; }
    public DateTime? FilterAvailableCollectionsTo { get; set; }
}