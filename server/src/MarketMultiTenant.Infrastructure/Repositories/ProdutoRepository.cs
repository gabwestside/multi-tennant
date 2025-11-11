using MarketMultiTenant.Domain.Entities;
using MarketMultiTenant.Domain.Repositories;
using MarketMultiTenant.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace MarketMultiTenant.Infrastructure.Repositories
{
    public class ProdutoRepository : Repository<Produto>, IProdutoRepository
    {
        public ProdutoRepository(TenantDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Produto>> GetByCategoriaAsync(string categoria, CancellationToken cancellationToken = default)
        {
            return await DbSet
                .Where(p => p.Categoria == categoria)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Produto>> GetProdutosComEstoqueBaixoAsync(int quantidadeMinima, CancellationToken cancellationToken = default)
        {
            return await DbSet
                .Where(p => p.EstoqueAtual < quantidadeMinima)
                .ToListAsync(cancellationToken);
        }

        public async Task<bool> ExistsByNomeAsync(string nome, CancellationToken cancellationToken = default)
        {
            return await DbSet.AnyAsync(p => p.Nome == nome, cancellationToken);
        }

        public async Task<(IEnumerable<Produto> Items, int TotalCount)> GetPagedAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
        {
            var totalCount = await DbSet.CountAsync(cancellationToken);
            var items = await DbSet
                .OrderBy(p => p.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (items, totalCount);
        }
    }
}
