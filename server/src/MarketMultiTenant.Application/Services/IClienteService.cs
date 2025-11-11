using MarketMultiTenant.Application.DTOs;
using MarketMultiTenant.Application.DTOs.Common;

namespace MarketMultiTenant.Application.Services
{
    public interface IClienteService
    {
        Task<Result<IEnumerable<ClienteDto>>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<Result<PagedResult<ClienteDto>>> GetPagedAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);
        Task<Result<ClienteDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<Result<ClienteComPedidosDto>> GetWithPedidosAsync(Guid id, CancellationToken cancellationToken = default);
        Task<Result<ClienteDto>> CreateAsync(CriarClienteRequest request, CancellationToken cancellationToken = default);
        Task<Result<ClienteDto>> UpdateAsync(Guid id, AtualizarClienteRequest request, CancellationToken cancellationToken = default);
        Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
