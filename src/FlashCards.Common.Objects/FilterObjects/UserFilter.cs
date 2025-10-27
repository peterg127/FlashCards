using FlashCards.Common.Objects.FilterObjects.Interfaces;

namespace FlashCards.Common.Objects.FilterObjects;

public sealed class UserFilter : IFilterObject
{
    public bool WithAttendedLectures { get; set; } = false;
    public bool WithCreatedCollections { get; set; } = false;
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public bool Ascending { get; set; } = true;
    public List<string>? SortFields { get; set; }
    public string? RoleEquals { get; set; }
}