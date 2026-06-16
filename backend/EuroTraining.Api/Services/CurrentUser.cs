using System.Security.Claims;

namespace EuroTraining.Api.Services;

public class CurrentUser
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUser(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    private ClaimsPrincipal? Principal => _httpContextAccessor.HttpContext?.User;

    public int? Id
    {
        get
        {
            var sub = Principal?.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? Principal?.FindFirstValue("sub");
            return int.TryParse(sub, out var id) ? id : null;
        }
    }

    public string? Email => Principal?.FindFirstValue(ClaimTypes.Email)
        ?? Principal?.FindFirstValue("email");

    public string? Role => Principal?.FindFirstValue(ClaimTypes.Role);

    public int? BranchId
    {
        get
        {
            var val = Principal?.FindFirstValue("branchId");
            return int.TryParse(val, out var id) ? id : null;
        }
    }

    public bool IsAdmin => Role == "Admin";
    public bool IsOperator => Role == "Operator";
    public bool IsAdminOrOperator => IsAdmin || IsOperator;
}
