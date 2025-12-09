using Microsoft.AspNetCore.Components;
using FlashCards.Common.Objects.Models.CardCollection;

namespace FlashCards.Web.App.Components;

public class CardCollectionCreatePage : ComponentBase
{
    [Parameter]
    public EventCallback<CardCollectionCreateModel> OnSubmit { get; set; }

    protected CardCollectionCreateModel Model { get; set; } =
        new CardCollectionCreateModel
        {
            Title = "",
            Description = "",
            CardsStartTime = DateTime.UtcNow.Date,
            CardsEndTime = DateTime.UtcNow.Date.AddDays(1),
            CreatorId = Guid.Empty // will be mocked on submit
        };


}