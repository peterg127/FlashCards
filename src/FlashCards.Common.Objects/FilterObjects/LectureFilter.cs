namespace FlashCards.Common.Objects.FilterObjects;

public sealed class LectureFilter
{
    public bool WithCardsInCardCollection { get; set; } = false;
    public bool WithCardResults { get; set; } = false;
}