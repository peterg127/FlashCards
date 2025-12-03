using System.Globalization;

namespace FlashCards.Api.App.Middlewares;

public class RequestCultureMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var culture = context.Request.Query["culture"];
        if (!string.IsNullOrWhiteSpace(culture))
        {
            var cultureInfo = new CultureInfo(culture);
            CultureInfo.CurrentCulture = cultureInfo;
            CultureInfo.CurrentUICulture = cultureInfo;
        }

        await next(context);
    }
}