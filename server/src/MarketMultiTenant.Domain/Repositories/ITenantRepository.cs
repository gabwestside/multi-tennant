using MarketMultiTenant.Domain.Entities;

namespace MarketMultiTenant.Domain.Repositories
{
    public interface ITenantRepository : IRepository<Tenant>
    {
        Task<Tenant?> GetByIdAsync(long id, CancellationToken cancellationToken = default);
        Task<IEnumerable<Tenant>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<Tenant> AddAsync(Tenant entity, CancellationToken cancellationToken = default);
        Task UpdateAsync(Tenant entity, CancellationToken cancellationToken = default);
        Task DeleteAsync(Tenant entity, CancellationToken cancellationToken = default);
        Task<Tenant?> GetByIdentifierAsync(Guid identifier, CancellationToken cancellationToken = default);
        Task<Tenant?> GetByIdentifierAsync(string identifier, CancellationToken cancellationToken = default);
        Task<Tenant?> GetBySchemaNameAsync(string schemaName, CancellationToken cancellationToken = default);
        Task<bool> ExistsByIdentifierAsync(string identifier, CancellationToken cancellationToken = default);
        Task<IEnumerable<Tenant>> GetActiveTenantsAsync(CancellationToken cancellationToken = default);
        Task<Tenant?> GetByTenantIdentifierAsync(string identifier, CancellationToken cancellationToken = default);
        Task<bool> ExistsByTenantIdentifierAsync(string identifier, CancellationToken cancellationToken = default);
    }
}
