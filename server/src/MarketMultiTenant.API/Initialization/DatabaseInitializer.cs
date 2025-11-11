using MarketMultiTenant.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace MarketMultiTenant.API.Initialization
{
    public class DatabaseInitializer
    {
        private readonly MasterDbContext _masterContext;
        private readonly RoleInitializer _roleInitializer;
        private readonly ILogger<DatabaseInitializer> _logger;

        public DatabaseInitializer(
            MasterDbContext masterContext,
            RoleInitializer roleInitializer,
            ILogger<DatabaseInitializer> logger)
        {
            _roleInitializer = roleInitializer;
            _masterContext = masterContext;
            _logger = logger;
        }

        public async Task InitializeAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                // Garantir que o banco de dados existe
                await _masterContext.Database.EnsureCreatedAsync(cancellationToken);
                _logger.LogInformation("Banco de dados verificado/criado com sucesso!");

                // Aplicar migrations pendentes
                await ApplyMigrationsAsync(cancellationToken);

                // Criar usuarios iniciais
                await _roleInitializer.InitializeAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao inicializar o banco de dados");
                throw;
            }
        }

        private async Task ApplyMigrationsAsync(CancellationToken cancellationToken)
        {
            var pendingMigrations = await _masterContext.Database.GetPendingMigrationsAsync(cancellationToken);

            if (pendingMigrations.Any())
            {
                _logger.LogInformation("Aplicando {Count} migrations pendentes...", pendingMigrations.Count());
                await _masterContext.Database.MigrateAsync(cancellationToken);
                _logger.LogInformation("Migrations aplicadas com sucesso!");
            }
            else
            {
                _logger.LogInformation("Nenhuma migration pendente.");
            }
        }
    }
}
