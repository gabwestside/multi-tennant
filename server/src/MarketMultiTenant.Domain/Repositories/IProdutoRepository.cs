using MarketMultiTenant.Domain.Entities;

namespace MarketMultiTenant.Domain.Repositories
{
    public interface IProdutoRepository : IRepository<Produto>
    {
        Task<IEnumerable<Produto>> GetByCategoriaAsync(string categoria, CancellationToken cancellationToken = default);
        Task<IEnumerable<Produto>> GetProdutosComEstoqueBaixoAsync(int quantidadeMinima, CancellationToken cancellationToken = default);
        Task<bool> ExistsByNomeAsync(string nome, CancellationToken cancellationToken = default);
        Task<(IEnumerable<Produto> Items, int TotalCount)> GetPagedAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    }
}
