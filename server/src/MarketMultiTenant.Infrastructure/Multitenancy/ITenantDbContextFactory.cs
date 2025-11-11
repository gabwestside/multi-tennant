using MarketMultiTenant.Infrastructure.Data;

namespace MarketMultiTenant.Infrastructure.Multitenancy
{
    public interface ITenantDbContextFactory
    {
        Task<TenantDbContext> CreateDbContextAsync(string tenantId, CancellationToken cancellationToken = default);
        TenantDbContext CreateDbContext(string schemaName);
    }
}
