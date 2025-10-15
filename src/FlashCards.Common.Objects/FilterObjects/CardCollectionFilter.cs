using FlashCards.Common.Enums;
using FlashCards.Common.Objects.FilterObjects.Interfaces;

namespace FlashCards.Common.Objects.FilterObjects;

public sealed class CardCollectionFilter : IFilterObject
{
    public bool WithCards { get; set; } = false;
    public bool WithCreator { get; set; } = false;
    public bool WithUsersAttendedLectures { get; set; } = false;
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public bool Ascending { get; set; } = true;
    public List<string>? SortFields { get; set; }
    public bool FilterAvailableCollections { get; set; } = false;
    public DateTime? CardsStartTime { get; set; }
    public DateTime? CardsEndTime { get; set; }
    public CardQuestionType? FilterByCardQuestionType { get; set; }
    public CardAnswerType? FilterByAnswerType { get; set; }
}