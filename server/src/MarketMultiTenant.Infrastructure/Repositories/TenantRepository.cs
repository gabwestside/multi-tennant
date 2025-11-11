using MarketMultiTenant.Domain.Entities;
using MarketMultiTenant.Domain.Repositories;
using MarketMultiTenant.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace MarketMultiTenant.Infrastructure.Repositories
{
    public class TenantRepository : ITenantRepository
    {
        private readonly MasterDbContext _context;

        public TenantRepository(MasterDbContext context)
        {
            _context = context;
        }

        public async Task<Tenant?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
        {
            return await _context.Tenants.FindAsync(new object[] { id }, cancellationToken);
        }

        public async Task<IEnumerable<Tenant>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Tenants.AsNoTracking().ToListAsync(cancellationToken);
        }

        public async Task<Tenant> AddAsync(Tenant entity, CancellationToken cancellationToken = default)
        {
            await _context.Tenants.AddAsync(entity, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            return entity;
        }

        public async Task UpdateAsync(Tenant entity, CancellationToken cancellationToken = default)
        {
            _context.Tenants.Update(entity);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteAsync(Tenant entity, CancellationToken cancellationToken = default)
        {
            _context.Tenants.Remove(entity);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<Tenant?> GetByIdentifierAsync(Guid identifier, CancellationToken cancellationToken = default)
        {
            return await _context.Tenants
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Identifier == identifier, cancellationToken);
        }

        public async Task<Tenant?> GetByIdentifierAsync(string identifier, CancellationToken cancellationToken = default)
        {
            return await _context.Tenants
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Identifier == Guid.Parse(identifier), cancellationToken);
        }

        public async Task<Tenant?> GetBySchemaNameAsync(string schemaName, CancellationToken cancellationToken = default)
        {
            return await _context.Tenants
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.SchemaName == schemaName, cancellationToken);
        }

        public async Task<bool> ExistsByIdentifierAsync(string identifier, CancellationToken cancellationToken = default)
        {
            return await _context.Tenants
                .AnyAsync(t => t.Identifier == Guid.Parse(identifier), cancellationToken);
        }

        public async Task<IEnumerable<Tenant>> GetActiveTenantsAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Tenants
                .AsNoTracking()
                .Where(t => t.Ativo)
                .ToListAsync(cancellationToken);
        }

        public async Task<Tenant?> GetByTenantIdentifierAsync(string identifier, CancellationToken cancellationToken = default)
        {
            return await _context.Tenants
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.TenantIdentifier == identifier, cancellationToken);
        }

        public async Task<bool> ExistsByTenantIdentifierAsync(string identifier, CancellationToken cancellationToken = default)
        {
            return await _context.Tenants
                .AnyAsync(t => t.TenantIdentifier == identifier, cancellationToken);
        }
    }
}
