using MarketMultiTenant.Application.DTOs;
using MarketMultiTenant.Application.DTOs.Common;

namespace MarketMultiTenant.Application.Services
{
    public interface IPedidoService
    {
        Task<Result<IEnumerable<PedidoDto>>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<Result<PagedResult<PedidoDto>>> GetPagedAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);
        Task<Result<PedidoDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<Result<IEnumerable<PedidoDto>>> GetByClienteIdAsync(Guid clienteId, CancellationToken cancellationToken = default);
        Task<Result<PedidoDto>> CreateAsync(CriarPedidoRequest request, CancellationToken cancellationToken = default);
        Task<Result> ProcessarPedidoAsync(Guid id, CancellationToken cancellationToken = default);
        Task<Result> ConcluirPedidoAsync(Guid id, CancellationToken cancellationToken = default);
        Task<Result> CancelarPedidoAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
