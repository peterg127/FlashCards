using FlashCards.Api.App.Middlewares;

namespace FlashCards.Api.App.Extensions;

public static class ApplicationBuilderExtensions
{
    public static IApplicationBuilder UseRequestCulture(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<RequestCultureMiddleware>();
    }
}