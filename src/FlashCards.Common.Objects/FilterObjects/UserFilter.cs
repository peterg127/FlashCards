using FlashCards.Common.Objects.FilterObjects.Interfaces;

namespace FlashCards.Common.Objects.FilterObjects;

public sealed class UserFilter : IFilterObject
{
    public bool WithCardResults { get; set; } = false;
    public bool WithCardCollections { get; set; } = false;
    public bool WithLessonResults { get; set; } = false;
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public bool Ascending { get; set; } = true;
    public bool SortByGivenName { get; set; } = false;
    public bool SortBySurname { get; set; } = false;
    public string? RoleEquals { get; set; }
}