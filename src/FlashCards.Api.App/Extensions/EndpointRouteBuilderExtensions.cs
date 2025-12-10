namespace FlashCards.Api.App.Extensions;

public static class EndpointRouteBuilderExtensions
{
    public static IEndpointRouteBuilder UseCardCollectionEndpoints(this IEndpointRouteBuilder endpointRouteBuilder)
    {
        var endpoints = new Endpoints.CardCollectionEndpoints();
        return endpoints.MapEndpoints(endpointRouteBuilder);
    }

    public static IEndpointRouteBuilder UseCardEndpoints(this IEndpointRouteBuilder endpointRouteBuilder)
    {
        var endpoints = new Endpoints.CardEndpoints();
        return endpoints.MapEndpoints(endpointRouteBuilder);
    }

    public static IEndpointRouteBuilder UseCardResultEndpoints(this IEndpointRouteBuilder endpointRouteBuilder)
    {
        var endpoints = new Endpoints.CardResultEndpoints();
        return endpoints.MapEndpoints(endpointRouteBuilder);
    }

    public static IEndpointRouteBuilder UseUserEndpoints(this IEndpointRouteBuilder endpointRouteBuilder)
    {
        var endpoints = new Endpoints.UserEndpoints();
        return endpoints.MapEndpoints(endpointRouteBuilder);
    }

    public static IEndpointRouteBuilder UseLectureEndpoints(this IEndpointRouteBuilder endpointRouteBuilder)
    {
        var endpoints = new Endpoints.LectureEndpoints();
        return endpoints.MapEndpoints(endpointRouteBuilder);
    }

    public static IEndpointRouteBuilder UseStatisticsEndpoints(this IEndpointRouteBuilder endpointRouteBuilder)
    {
        var endpoints = new Endpoints.StatisticsEndpoints();
        return endpoints.MapEndpoints(endpointRouteBuilder);
    }
}