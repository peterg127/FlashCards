using Duende.IdentityServer;
using Duende.IdentityServer.Models;
using Duende.IdentityServer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FlashCards.IdentityProvider.BL.Facades;
using FlashCards.IdentityProvider.BL.Models;

namespace FlashCards.IdentityProvider.App.Pages.Create;

[SecurityHeaders]
[Authorize(Roles = "admin")]
public class Index : PageModel
{
    private readonly IAppUserFacade _appUserFacade;
    private readonly IIdentityServerInteractionService _interaction;

    [BindProperty]
    public InputModel Input { get; set; } = default!;

    public Index(
        IIdentityServerInteractionService interaction,
        IAppUserFacade appUserFacade)
    {
        _interaction = interaction;
        _appUserFacade = appUserFacade;
    }

    public IActionResult OnGet(string? returnUrl)
    {
        Input = new InputModel { ReturnUrl = returnUrl };
        return Page();
    }

    public async Task<IActionResult> OnPost()
    {
        var context = await _interaction.GetAuthorizationContextAsync(Input.ReturnUrl);

        if (Input.Button != "create")
        {
            if (context != null)
            {
                await _interaction.DenyAuthorizationAsync(context, AuthorizationError.AccessDenied);

                if (context.IsNativeClient())
                {
                    return this.LoadingPage(Input.ReturnUrl);
                }

                return Redirect(Input.ReturnUrl ?? "~/");
            }
            else
            {
                return Redirect("~/");
            }
        }

        // Check if username already exists
        var existingUser = await _appUserFacade.GetUserByUserNameAsync(Input.Username);
        if (existingUser != null)
        {
            ModelState.AddModelError("Input.Username", "Username already exists");
        }

        if (ModelState.IsValid)
        {
            try
            {
                var appUserModel = new AppUserCreateModel
                {
                    UserName = Input.Username,
                    Password = Input.Password,
                    Email = Input.Email ?? "",
                    Subject = Guid.NewGuid().ToString()
                };

                var userId = await _appUserFacade.CreateAppUserAsync(appUserModel);

                var isuser = new IdentityServerUser(userId.ToString())
                {
                    DisplayName = Input.Username
                };

                await HttpContext.SignInAsync(isuser);

                if (context != null)
                {
                    if (context.IsNativeClient())
                    {
                        return this.LoadingPage(Input.ReturnUrl);
                    }

                    return Redirect(Input.ReturnUrl ?? "~/");
                }

                if (Url.IsLocalUrl(Input.ReturnUrl))
                {
                    return Redirect(Input.ReturnUrl);
                }
                else if (string.IsNullOrEmpty(Input.ReturnUrl))
                {
                    return Redirect("~/");
                }
                else
                {
                    throw new ArgumentException("invalid return URL");
                }
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError("", ex.Message);
            }
        }

        return Page();
    }
}