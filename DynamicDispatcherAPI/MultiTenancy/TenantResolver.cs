
public interface ITenantResolver
{
    string GetTenantId(HttpContext context);
}

public class TenantResolver : ITenantResolver
{
    public string GetTenantId(HttpContext context)
    {
        if (context.Request.Headers.TryGetValue("X-Tenant-Id", out var t))
            return t;

        return context.User?.FindFirst("tid")?.Value ?? "default";
    }
}
