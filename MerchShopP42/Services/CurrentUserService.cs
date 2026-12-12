namespace MerchShopP42.Services;


public interface ICurrentUserService
{
    public string? UserId { get; }
}


public class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
    public string? UserId => httpContextAccessor.HttpContext?.User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
}
