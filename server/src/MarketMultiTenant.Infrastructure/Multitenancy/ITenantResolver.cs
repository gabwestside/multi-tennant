using MarketMultiTenant.Domain.Entities;

namespace MarketMultiTenant.Infrastructure.Multitenancy
{
    public interface ITenantResolver
    {
        Task<Tenant?> ResolverTenantAsync(string identificador, CancellationToken cancellationToken = default);
        Task<bool> ValidateUserTenant(string identificador, Guid userIdentifier, CancellationToken cancellationToken = default);
        Task<string> CriarSchemaAsync(string schemaName, CancellationToken cancellationToken = default);
        Task EnsureSchemaExistsAsync(string schemaName, CancellationToken cancellationToken = default);
    }
}
