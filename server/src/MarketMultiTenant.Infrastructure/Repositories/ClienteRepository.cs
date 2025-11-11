using MarketMultiTenant.Domain.Entities;
using MarketMultiTenant.Domain.Repositories;
using MarketMultiTenant.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace MarketMultiTenant.Infrastructure.Repositories
{
    public class ClienteRepository : Repository<Cliente>, IClienteRepository
    {
        public ClienteRepository(TenantDbContext context) : base(context)
        {
        }

        public async Task<Cliente?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
        {
            return await DbSet
                .FirstOrDefaultAsync(c => c.Email == email, cancellationToken);
        }

        public async Task<Cliente?> GetByCpfAsync(string cpf, CancellationToken cancellationToken = default)
        {
            return await DbSet
                .FirstOrDefaultAsync(c => c.Cpf == cpf, cancellationToken);
        }

        public async Task<Cliente?> GetWithPedidosAsync(Guid identifier, CancellationToken cancellationToken = default)
        {
            return await DbSet
                .Include(c => c.Pedidos)
                .FirstOrDefaultAsync(c => EF.Property<Guid>(c, "Identifier") == identifier, cancellationToken);
        }

        public async Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default)
        {
            return await DbSet.AnyAsync(c => c.Email == email, cancellationToken);
        }

        public async Task<bool> ExistsByCpfAsync(string cpf, CancellationToken cancellationToken = default)
        {
            return await DbSet.AnyAsync(c => c.Cpf == cpf, cancellationToken);
        }

        public async Task<(IEnumerable<Cliente> Items, int TotalCount)> GetPagedAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
        {
            var totalCount = await DbSet.CountAsync(cancellationToken);
            var items = await DbSet
                .OrderBy(c => c.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (items, totalCount);
        }
    }
}
