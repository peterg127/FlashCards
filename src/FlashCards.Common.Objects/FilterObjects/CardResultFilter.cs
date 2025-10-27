namespace FlashCards.Common.Objects.FilterObjects;

public sealed class CardResultFilter
{
    public bool WithCard { get; set; } = false;
    public bool WithUser { get; set; } = false;
    public bool WithLecture { get; set; } = false;
}