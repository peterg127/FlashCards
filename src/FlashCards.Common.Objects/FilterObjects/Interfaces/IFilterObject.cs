namespace FlashCards.Common.Objects.FilterObjects.Interfaces;

public interface IFilterObject
{
    public int Page { get; set; }
    public int PageSize { get; set; }
}