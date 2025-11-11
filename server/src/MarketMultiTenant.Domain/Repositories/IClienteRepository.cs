using MarketMultiTenant.Domain.Entities;

namespace MarketMultiTenant.Domain.Repositories
{
    public interface IClienteRepository : IRepository<Cliente>
    {
        Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default);
        Task<bool> ExistsByCpfAsync(string cpf, CancellationToken cancellationToken = default);
        Task<Cliente?> GetWithPedidosAsync(Guid identifier, CancellationToken cancellationToken = default);
        Task<(IEnumerable<Cliente> Items, int TotalCount)> GetPagedAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    }
}
