namespace FlashCards.Common.Objects.Models.Shared;

public class PagedResult<T>
{
    public required IList<T> Items { get; set; } = [];
    public required int Page { get; set; }
    public required int PageSize { get; set; }
    public required int TotalCount { get; set; }
}