using FlashCards.Common.Objects.FilterObjects.Interfaces;

namespace FlashCards.Common.Objects.FilterObjects;

public sealed class CardFilter
{
    public bool WithCardResult { get; set; } = false;
    public bool WithCardCollections { get; set; } = false;
}