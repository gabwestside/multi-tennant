namespace MarketMultiTenant.Domain.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        IProdutoRepository Produtos { get; }
        IClienteRepository Clientes { get; }
        IPedidoRepository Pedidos { get; }

        Task<int> CommitAsync(CancellationToken cancellationToken = default);
        Task RollbackAsync(CancellationToken cancellationToken = default);
    }
}
