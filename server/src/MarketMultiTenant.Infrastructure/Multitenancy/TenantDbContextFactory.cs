using MarketMultiTenant.Infrastructure.Data; // TenantModelCacheKeyFactory
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore.Infrastructure; // IModelCacheKeyFactory
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace MarketMultiTenant.Infrastructure.Multitenancy
{
    public class TenantDbContextFactory : ITenantDbContextFactory
    {
        private readonly IConfiguration _configuration;
        private readonly ITenantResolver _tenantResolver;
        private readonly ITenantContext _tenantContext;
        private readonly ILogger<TenantDbContextFactory> _logger;

        public TenantDbContextFactory(
            IConfiguration configuration,
            ITenantResolver tenantResolver,
            ITenantContext tenantContext,
            ILogger<TenantDbContextFactory> logger)
        {
            _logger = logger;
            _configuration = configuration;
            _tenantResolver = tenantResolver;
            _tenantContext = tenantContext;
        }

        public async Task<TenantDbContext> CreateDbContextAsync(string tenantId, CancellationToken cancellationToken = default)
        {
            _logger.LogTrace($"[TenantDbContextFactory] CreateDbContextAsync chamado para tenant: {tenantId}");

            var tenant = await _tenantResolver.ResolverTenantAsync(tenantId, cancellationToken);

            if (tenant == null)
            {
                _logger.LogTrace($"[TenantDbContextFactory] ERRO: Tenant '{tenantId}' não encontrado!");
                throw new InvalidOperationException($"Tenant '{tenantId}' não encontrado ou inativo");
            }

            _logger.LogTrace($"[TenantDbContextFactory] Tenant encontrado: {tenant.Nome} | Schema: {tenant.SchemaName}");
            return CreateDbContext(tenant.SchemaName);
        }

        public TenantDbContext CreateDbContext(string schemaName)
        {
            _logger.LogTrace($"[TenantDbContextFactory] CreateDbContext chamado para schema: {schemaName}");

            var connectionString = _configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string não configurada");

            var optionsBuilder = new DbContextOptionsBuilder<TenantDbContext>();

            // CRÍTICO: Incluir schemaName nas opções para evitar cache do modelo do EF Core
            // Cada schema precisa ter seu próprio conjunto de opções para garantir isolamento
            optionsBuilder.UseNpgsql(
                connectionString,
                npgsqlOptions =>
                {
                    npgsqlOptions.MigrationsHistoryTable("__EFMigrationsHistory", schemaName);
                    // Adicionar o schema no SearchPath para garantir isolamento
                    npgsqlOptions.UseQuerySplittingBehavior(QuerySplittingBehavior.SingleQuery);
                }
            );

            // Melhor visibilidade em desenvolvimento
            optionsBuilder.EnableSensitiveDataLogging();
            optionsBuilder.EnableDetailedErrors();

            // Registra factory customizada para cache de modelo por schema
            optionsBuilder.ReplaceService<IModelCacheKeyFactory, TenantModelCacheKeyFactory>();
            // Registra interceptor para normalizar DateTimes para UTC antes de persistir
            optionsBuilder.AddInterceptors(new UtcDateTimeSaveChangesInterceptor());

            var context = new TenantDbContext(optionsBuilder.Options, schemaName);
            _logger.LogTrace($"[TenantDbContextFactory] DbContext criado - Instance: {context.InstanceId} | Schema: {context.SchemaName}");

            return context;
        }
    }

    public class TenantDbContextDesignTimeFactory : IDesignTimeDbContextFactory<TenantDbContext>
    {
        public TenantDbContext CreateDbContext(string[] args)
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            var connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string não configurada");

            var optionsBuilder = new DbContextOptionsBuilder<TenantDbContext>();
            optionsBuilder.UseNpgsql(connectionString);

            // Use a default schema for migrations
            return new TenantDbContext(optionsBuilder.Options, "public");
        }
    }
}
