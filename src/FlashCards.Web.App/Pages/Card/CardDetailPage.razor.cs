using System.Collections.Generic;
using System.Threading.Tasks;
using FlashCards.Common.Objects.Models;
using FlashCards.Common.Objects.Models.Card;
using FlashCards.Web.BL.Facades;
using Microsoft.AspNetCore.Components;

namespace FlashCards.Web.App.Pages
{
    public class CardDetailPageBase : ComponentBase
    {
        [Inject]
        protected CardFacade CardFacade { get; set; } = null!;

        protected ICollection<CardDetailModel> Cards { get; set; } = new List<CardDetailModel>();

        protected override async Task OnInitializedAsync()
        {
            //Cards = await CardFacade.GetByIdAsync();
            await base.OnInitializedAsync();
        }
    }
}