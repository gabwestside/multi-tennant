using MarketMultiTenant.Infrastructure.Multitenancy;
using System.Text.Json;

namespace MarketMultiTenant.API.Middlewares
{
    public class TenantMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<TenantMiddleware> _logger;

        public TenantMiddleware(RequestDelegate next, ILogger<TenantMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context, ITenantContext tenantContext, ITenantResolver tenantResolver)
        {
            _logger.LogInformation("===== NOVA REQUISIÇÃO ===== Path: {Path}", context.Request.Path);

            // Limpar tenant anterior
            tenantContext.ClearTenant();
            _logger.LogDebug("Tenant limpo");

            // Estratégia 1: Header HTTP (X-Tenant-Id) - Para compatibilidade
            var tenantFromHeader = context.Request.Headers["X-Tenant-Id"].FirstOrDefault();

            // Estratégia 2: JWT Token Claim (tenantId) - Prioridade alta
            var tenantFromJwt = context.User.FindFirst("tenantId")?.Value;

            // Estratégia 3: Query string
            var tenantFromQuery = context.Request.Query["tenant"].FirstOrDefault();

            // Estratégia 4: Subdomínio (ex: supermercado-centro.api.com)
            var host = context.Request.Host.Host;
            var tenantFromSubdomain = ExtractTenantFromSubdomain(host);

            _logger.LogDebug("Header: {Header} | JWT: {Jwt} | Query: {Query} | Subdomain: {Subdomain}",
                tenantFromHeader, tenantFromJwt, tenantFromQuery, tenantFromSubdomain);

            // Definir tenant com prioridade: JWT > Header > Query > Subdomínio
            var tenantId = tenantFromJwt ?? tenantFromHeader ?? tenantFromQuery ?? tenantFromSubdomain;

            if (!string.IsNullOrEmpty(tenantId))
            {
                // Verificar se o tenant existe e está ativo
                var tenant = await tenantResolver.ResolverTenantAsync(tenantId);
                
                if (tenant == null)
                {
                    _logger.LogWarning("Tenant '{TenantId}' não encontrado ou inativo", tenantId);
                    context.Response.StatusCode = StatusCodes.Status400BadRequest;
                    context.Response.ContentType = "application/json";
                    var errorResponse = new { error = "Ocorreu um erro interno." };
                    await context.Response.WriteAsync(JsonSerializer.Serialize(errorResponse));
                    return;
                }

                try
                {
                    var userIdClaim = context.User.FindFirst("sub") ?? context.User.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier");

                    bool hasUserTenant = await tenantResolver.ValidateUserTenant(tenantId, Guid.Parse(userIdClaim!.Value));

                    string role = context.User.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/role")!.Value;

                    if (!hasUserTenant && !role.Equals("Admin"))
                    {
                        _logger.LogWarning("Usuário não pertence ao tenant '{TenantId}'", tenantId);
                        context.Response.StatusCode = StatusCodes.Status400BadRequest;
                        context.Response.ContentType = "application/json";
                        var errorResponse = new { error = "Ocorreu um erro interno." };
                        await context.Response.WriteAsync(JsonSerializer.Serialize(errorResponse));
                        return;
                    }

                    tenantContext.SetTenant(tenantId);
                    _logger.LogInformation("Tenant DEFINIDO: {TenantId}", tenantId);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "ERRO ao definir tenant: {TenantId}", tenantId);
                }
            }
            else
            {
                _logger.LogDebug("NENHUM tenant encontrado");

                if (!context.Request.Path.StartsWithSegments("/api/auth"))
                {
                    string role = context.User.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/role")?.Value;

                    if (new List<string> { "Admin", "AdminTenant" }.Contains(role))
                    {
                        if (context.Request.Path.StartsWithSegments("/api/users"))
                        {
                            if (role.Equals("AdminTenant") && tenantFromJwt == null)
                            {
                                _logger.LogWarning("Tenant não encontrado");
                                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                                context.Response.ContentType = "application/json";
                                var errorResponse = new { error = "Ocorreu um erro interno." };
                                await context.Response.WriteAsync(JsonSerializer.Serialize(errorResponse));
                                return;
                            }
                            else if (role.Equals("Admin"))
                            {

                            }
                        }
                    }
                    else
                    {
                        _logger.LogWarning("Tenant não encontrado");
                        context.Response.StatusCode = StatusCodes.Status400BadRequest;
                        context.Response.ContentType = "application/json";
                        var errorResponse = new { error = "Ocorreu um erro interno." };
                        await context.Response.WriteAsync(JsonSerializer.Serialize(errorResponse));
                        return;
                    }
                }
            }

            await _next(context);
            _logger.LogInformation("===== FIM REQUISIÇÃO =====");
        }

        private static string? ExtractTenantFromSubdomain(string host)
        {
            // Remove porta se existir
            var hostWithoutPort = host.Split(':')[0];

            // Extrai o primeiro segmento do domínio
            var segments = hostWithoutPort.Split('.');

            if (segments.Length > 2)
            {
                return segments[0];
            }

            return null;
        }
    }
}
