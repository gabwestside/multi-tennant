using MarketMultiTenant.Application.DTOs;
using MarketMultiTenant.Application.DTOs.Common;

namespace MarketMultiTenant.Application.Services
{
    public interface ITenantService
    {
        Task<Result<IEnumerable<TenantDto>>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<Result<TenantDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<Result<TenantDto>> CreateAsync(CriarTenantRequest request, bool seedData = true, CancellationToken cancellationToken = default);
        Task<Result<TenantDto>> AtivarAsync(Guid id, CancellationToken cancellationToken = default);
        Task<Result<TenantDto>> DesativarAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
