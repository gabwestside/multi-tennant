using Microsoft.Extensions.Logging;

namespace MarketMultiTenant.Infrastructure.Data.Seeders
{
    public class DatabaseSeeder
    {
        private readonly RoleSeeder _roleSeeder;
        private readonly UserSeeder _userSeeder;
        private readonly TenantDataSeeder _tenantDataSeeder;
        private readonly ILogger<DatabaseSeeder> _logger;

        public DatabaseSeeder(
            RoleSeeder roleSeeder,
            UserSeeder userSeeder,
            TenantDataSeeder tenantDataSeeder,
            ILogger<DatabaseSeeder> _logger)
        {
            _roleSeeder = roleSeeder;
            _userSeeder = userSeeder;
            _tenantDataSeeder = tenantDataSeeder;
            this._logger = _logger;
        }

        public async Task InitializeRolesAsync(CancellationToken cancellationToken = default)
        {
            await _roleSeeder.SeedRolesAsync(cancellationToken);
        }

        public async Task SeedUsersForTenantAsync(string tenantId, int userCount = 10, CancellationToken cancellationToken = default)
        {
            await _userSeeder.SeedUsersAsync(tenantId, userCount, cancellationToken);
        }

        public async Task SeedUsersForAllTenantsAsync(int userCount = 10, CancellationToken cancellationToken = default)
        {
            await _userSeeder.SeedUsersForAllTenantsAsync(userCount, cancellationToken);
        }

        public async Task SeedTenantDataAsync(string tenantId, CancellationToken cancellationToken = default)
        {
            await _tenantDataSeeder.SeedAsync(tenantId, cancellationToken);
        }

        public async Task SeedAllTenantsDataAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("SeedAllTenantsDataAsync não implementado - use SeedTenantDataAsync para tenants específicos");
                // Método mantido para futura implementação
                await Task.CompletedTask;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao fazer seed de dados para todos os tenants");
                throw;
            }
        }
    }
}
