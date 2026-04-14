
public class TenantMiddleware
{
    private readonly RequestDelegate _next;

    public TenantMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task Invoke(HttpContext context, TenantContext tenant, ITenantResolver resolver)
    {
        tenant.TenantId = resolver.GetTenantId(context);
        await _next(context);
    }
}
