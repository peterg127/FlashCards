using System.Collections.Generic;
using System.Threading.Tasks;
using FlashCards.Common.Objects.Models;
using FlashCards.Common.Objects.Models.Card;
using FlashCards.Web.BL.Facades;
using Microsoft.AspNetCore.Components;

namespace FlashCards.Web.App.Pages
{
    public class CardListPageBase : ComponentBase
    {
        [Inject]
        protected CardFacade CardFacade { get; set; } = null!;

        protected ICollection<CardListModel> Cards { get; set; } = new List<CardListModel>();

        protected override async Task OnInitializedAsync()
        {
            Cards = await CardFacade.GetAllAsync(2, 10);
            await base.OnInitializedAsync();
        }
    }
}