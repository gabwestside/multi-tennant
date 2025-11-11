using MarketMultiTenant.Domain.Entities;
using MarketMultiTenant.Domain.Enums;

namespace MarketMultiTenant.Domain.Repositories
{
    public interface IPedidoRepository : IRepository<Pedido>
    {
        Task<IEnumerable<Pedido>> GetByClienteIdAsync(Guid clienteIdentifier, CancellationToken cancellationToken = default);
        Task<IEnumerable<Pedido>> GetByStatusAsync(StatusPedido status, CancellationToken cancellationToken = default);
        Task<Pedido?> GetWithItensAsync(Guid identifier, CancellationToken cancellationToken = default);
        Task<IEnumerable<Pedido>> GetPedidosPorPeriodoAsync(DateTime dataInicio, DateTime dataFim, CancellationToken cancellationToken = default);
        Task<(IEnumerable<Pedido> Items, int TotalCount)> GetPagedAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    }
}
