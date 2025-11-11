using MarketMultiTenant.Domain.Entities;

namespace MarketMultiTenant.Domain.Repositories
{
    public interface IUserTenantRepository
    {
        Task<UserTenant?> GetByIdAsync(long id, CancellationToken cancellationToken = default);
        Task<UserTenant?> GetByIdentifierAsync(Guid identifier, CancellationToken cancellationToken = default);
        Task<UserTenant?> GetByUserAndTenantAsync(long userId, long? tenantId, CancellationToken cancellationToken = default);
        Task<IEnumerable<UserTenant>> GetByUserIdAsync(long userId, CancellationToken cancellationToken = default);
        Task<IEnumerable<UserTenant>> GetByTenantIdAsync(long tenantId, CancellationToken cancellationToken = default);
        Task<IEnumerable<UserTenant>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<UserTenant> AddAsync(UserTenant userTenant, CancellationToken cancellationToken = default);
        Task UpdateAsync(UserTenant userTenant, CancellationToken cancellationToken = default);
        Task DeleteAsync(long id, CancellationToken cancellationToken = default);
        Task<bool> ExistsAsync(long userId, long? tenantId, CancellationToken cancellationToken = default);
    }
}
