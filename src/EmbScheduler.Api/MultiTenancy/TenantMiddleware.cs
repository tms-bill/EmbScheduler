using EmbScheduler.Core.Interfaces;

namespace EmbScheduler.Api.MultiTenancy;

public class TenantMiddleware
{
    private readonly RequestDelegate _next;

    public TenantMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, ITenantRepository tenantRepository)
    {
        var tenantIdentifier = ExtractTenantIdentifier(context);

        if (!string.IsNullOrEmpty(tenantIdentifier))
        {
            var tenant = await tenantRepository.GetByIdentifierAsync(tenantIdentifier);

            if (tenant != null && tenant.IsActive)
            {
                context.Items["TenantId"] = tenant.Id;
                context.Items["TenantIdentifier"] = tenant.Identifier;
            }
            else
            {
                context.Response.StatusCode = 404;
                await context.Response.WriteAsJsonAsync(new { error = "Tenant not found or inactive" });
                return;
            }
        }

        await _next(context);
    }

    private string? ExtractTenantIdentifier(HttpContext context)
    {
        if (context.Request.Headers.TryGetValue("X-Tenant-Id", out var headerValue))
        {
            return headerValue.ToString();
        }

        if (context.Request.Query.TryGetValue("tenantId", out var queryValue))
        {
            return queryValue.ToString();
        }

        var host = context.Request.Host.Host;
        var parts = host.Split('.');
        if (parts.Length > 2)
        {
            return parts[0];
        }

        return null;
    }
}
