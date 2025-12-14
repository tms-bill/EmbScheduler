using EmbScheduler.Core.Interfaces;

namespace EmbScheduler.Api.MultiTenancy;

public class TenantResolver : ITenantResolver
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public TenantResolver(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public int GetTenantId()
    {
        var context = _httpContextAccessor.HttpContext;
        if (context?.Items.ContainsKey("TenantId") == true)
        {
            return (int)context.Items["TenantId"]!;
        }
        return 0;
    }

    public string GetTenantIdentifier()
    {
        var context = _httpContextAccessor.HttpContext;
        if (context?.Items.ContainsKey("TenantIdentifier") == true)
        {
            return (string)context.Items["TenantIdentifier"]!;
        }
        return string.Empty;
    }
}
