using FlashCards.Common.Objects.FilterObjects.Interfaces;

namespace FlashCards.Common.Objects.FilterObjects;

public sealed class CardFilter : IFilterObject
{
    public bool WithCardResult { get; set; } = false;
    public bool WithCardCollections { get; set; } = false;
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public bool Ascending { get; set; } = true;
    public bool SortByCardQuestionType { get; set; } = false;
    public bool FilterByQuestionType { get; set; } = false;
    public bool FilterByAnswerType { get; set; } = false;
}