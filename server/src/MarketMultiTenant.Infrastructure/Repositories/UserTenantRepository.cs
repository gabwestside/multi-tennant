using MarketMultiTenant.Domain.Entities;
using MarketMultiTenant.Domain.Repositories;
using MarketMultiTenant.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace MarketMultiTenant.Infrastructure.Repositories
{
    public class UserTenantRepository : IUserTenantRepository
    {
        private readonly MasterDbContext _context;

        public UserTenantRepository(MasterDbContext context)
        {
            _context = context;
        }

        public async Task<UserTenant?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
        {
            return await _context.UserTenants
                .Include(ut => ut.ApplicationUser)
                .Include(ut => ut.Tenant)
                .FirstOrDefaultAsync(ut => ut.Id == id, cancellationToken);
        }

        public async Task<UserTenant?> GetByIdentifierAsync(Guid identifier, CancellationToken cancellationToken = default)
        {
            return await _context.UserTenants
                .Include(ut => ut.ApplicationUser)
                .Include(ut => ut.Tenant)
                .FirstOrDefaultAsync(ut => ut.Identifier == identifier, cancellationToken);
        }

        public async Task<UserTenant?> GetByUserAndTenantAsync(long userId, long? tenantId, CancellationToken cancellationToken = default)
        {
            return await _context.UserTenants
                .Include(ut => ut.ApplicationUser)
                .Include(ut => ut.Tenant)
                .FirstOrDefaultAsync(ut =>
                    ut.ApplicationUserId == userId &&
                    ut.TenantId == tenantId,
                    cancellationToken);
        }

        public async Task<IEnumerable<UserTenant>> GetByUserIdAsync(long userId, CancellationToken cancellationToken = default)
        {
            return await _context.UserTenants
                .Include(ut => ut.ApplicationUser)
                .Include(ut => ut.Tenant)
                .Where(ut => ut.ApplicationUserId == userId)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<UserTenant>> GetByTenantIdAsync(long tenantId, CancellationToken cancellationToken = default)
        {
            return await _context.UserTenants
                .Include(ut => ut.ApplicationUser)
                .Include(ut => ut.Tenant)
                .Where(ut => ut.TenantId == tenantId)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<UserTenant>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _context.UserTenants
                .Include(ut => ut.ApplicationUser)
                .Include(ut => ut.Tenant)
                .ToListAsync(cancellationToken);
        }

        public async Task<UserTenant> AddAsync(UserTenant userTenant, CancellationToken cancellationToken = default)
        {
            _context.UserTenants.Add(userTenant);
            await _context.SaveChangesAsync(cancellationToken);
            return userTenant;
        }

        public async Task UpdateAsync(UserTenant userTenant, CancellationToken cancellationToken = default)
        {
            _context.UserTenants.Update(userTenant);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteAsync(long id, CancellationToken cancellationToken = default)
        {
            var userTenant = await GetByIdAsync(id, cancellationToken);
            if (userTenant != null)
            {
                _context.UserTenants.Remove(userTenant);
                await _context.SaveChangesAsync(cancellationToken);
            }
        }

        public async Task<bool> ExistsAsync(long userId, long? tenantId, CancellationToken cancellationToken = default)
        {
            return await _context.UserTenants
                .AnyAsync(ut =>
                    ut.ApplicationUserId == userId &&
                    ut.TenantId == tenantId,
                    cancellationToken);
        }
    }
}
