using System.Security.Claims;

namespace FlashCards.Api.App.Endpoints
{
    public abstract class EndpointsBase
    {
        public abstract IEndpointRouteBuilder MapEndpoints(IEndpointRouteBuilder endpointRouteBuilder);

        public Guid? GetUserId(IHttpContextAccessor httpContextAccessor)
        {
            var idValue = httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return Guid.TryParse(idValue, out var id) ? id : null;
        }

        public bool IsUserInRole(IHttpContextAccessor httpContextAccessor, string role)
            => httpContextAccessor.HttpContext?.User.IsInRole(role)
               ?? false;

        public IList<string> GetUserRoles(IHttpContextAccessor httpContextAccessor)
            => httpContextAccessor.HttpContext?.User.Claims
                   .Where(c => c.Type == ClaimTypes.Role)
                   .Select(c => c.Value)
                   .ToList()
               ?? [];
    }
}
