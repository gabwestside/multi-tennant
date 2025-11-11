using MarketMultiTenant.Domain.Entities;
using MarketMultiTenant.Domain.Enums;
using MarketMultiTenant.Domain.Repositories;
using MarketMultiTenant.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace MarketMultiTenant.Infrastructure.Repositories
{
    public class PedidoRepository : Repository<Pedido>, IPedidoRepository
    {
        public PedidoRepository(TenantDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Pedido>> GetByClienteIdAsync(Guid clienteIdentifier, CancellationToken cancellationToken = default)
        {
            // Encontrar cliente pelo Identifier e depois buscar pedidos por ClienteId (long)
            var cliente = await Context.Set<Cliente>()
                .FirstOrDefaultAsync(c => EF.Property<Guid>(c, "Identifier") == clienteIdentifier, cancellationToken);

            if (cliente == null) return Enumerable.Empty<Pedido>();

            return await DbSet
                .Where(p => p.ClienteId == cliente.Id)
                .Include(p => p.Cliente)
                .Include(p => p.Itens)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Pedido>> GetByStatusAsync(StatusPedido status, CancellationToken cancellationToken = default)
        {
            return await DbSet
                .Where(p => p.Status == status)
                .Include(p => p.Cliente)
                .ToListAsync(cancellationToken);
        }

        public async Task<Pedido?> GetWithItensAsync(Guid identifier, CancellationToken cancellationToken = default)
        {
            return await DbSet
                .Include(p => p.Cliente)
                .Include(p => p.Itens)
                .ThenInclude(i => i.Produto)
                .FirstOrDefaultAsync(p => EF.Property<Guid>(p, "Identifier") == identifier, cancellationToken);
        }

        public async Task<IEnumerable<Pedido>> GetPedidosPorPeriodoAsync(DateTime dataInicio, DateTime dataFim, CancellationToken cancellationToken = default)
        {
            return await DbSet
                .Where(p => p.DataCriacao >= dataInicio && p.DataCriacao <= dataFim)
                .Include(p => p.Cliente)
                .ToListAsync(cancellationToken);
        }

        public async Task<(IEnumerable<Pedido> Items, int TotalCount)> GetPagedAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
        {
            var totalCount = await DbSet.CountAsync(cancellationToken);
            var items = await DbSet
                .Include(p => p.Cliente)
                .OrderBy(p => p.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (items, totalCount);
        }
    }

}
