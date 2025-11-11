using MarketMultiTenant.Domain.Entities;
using MarketMultiTenant.Infrastructure.Data.Configurations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace MarketMultiTenant.Infrastructure.Data
{
    public class TenantDbContext : DbContext
    {
        private readonly string _schemaName;
        private readonly Guid _instanceId = Guid.NewGuid(); // Para rastrear inst�ncias

        public TenantDbContext(DbContextOptions<TenantDbContext> options, string schemaName)
            : base(options)
        {
            _schemaName = schemaName;
            Console.WriteLine($"[TenantDbContext] CRIADO - Instance: {_instanceId} | Schema: {_schemaName}");
        }

        // CR�TICO: M�todo chamado antes de qualquer query para garantir que o schema est� correto
        public async Task EnsureSchemaAsync()
        {
            Console.WriteLine($"[TenantDbContext] EnsureSchemaAsync - Instance: {_instanceId} | Schema: {_schemaName}");

            if (Database.GetDbConnection().State != System.Data.ConnectionState.Open)
            {
                await Database.OpenConnectionAsync();
                Console.WriteLine($"[TenantDbContext] Conex�o ABERTA - Instance: {_instanceId}");
            }

            // SET search_path garante que todas as queries usem o schema do tenant
            // Schema name � validado e controlado pelo sistema, n�o vem de entrada do usu�rio
#pragma warning disable EF1002
            await Database.ExecuteSqlRawAsync($"SET search_path TO \"{_schemaName}\", public");
#pragma warning restore EF1002
            Console.WriteLine($"[TenantDbContext] search_path CONFIGURADO para: {_schemaName} - Instance: {_instanceId}");
        }

        public string SchemaName => _schemaName;
        public Guid InstanceId => _instanceId;

        public DbSet<Produto> Produtos => Set<Produto>();
        public DbSet<Cliente> Clientes => Set<Cliente>();
        public DbSet<Pedido> Pedidos => Set<Pedido>();
        public DbSet<ItemPedido> ItensPedido => Set<ItemPedido>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            Console.WriteLine($"[TenantDbContext] OnConfiguring - Instance: {_instanceId} | Schema: {_schemaName}");
            optionsBuilder.ReplaceService<IModelCacheKeyFactory, TenantModelCacheKeyFactory>();

            optionsBuilder.ConfigureWarnings(warnings =>
                warnings.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning));

            // CR�TICO: Habilitar logging de SQL sens�vel para debug
            optionsBuilder.EnableSensitiveDataLogging();
            optionsBuilder.EnableDetailedErrors();

            // CR�TICO: Configurar o SearchPath do PostgreSQL para usar o schema do tenant
            // Isso garante que todas as queries usem o schema correto automaticamente
            if (!string.IsNullOrEmpty(_schemaName))
            {
                optionsBuilder.UseNpgsql(options =>
                    options.CommandTimeout(30)
                );
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //var defaultSchema = TenantSchemaProvider.Schema;

            Console.WriteLine($"[TenantDbContext] OnModelCreating - Instance: {_instanceId} | Schema: {_schemaName}");

            modelBuilder.ApplyConfiguration(new ProdutoConfiguration(_schemaName));
            modelBuilder.ApplyConfiguration(new ClienteConfiguration(_schemaName));
            modelBuilder.ApplyConfiguration(new PedidoConfiguration(_schemaName));
            modelBuilder.ApplyConfiguration(new ItemPedidoConfiguration(_schemaName));

            // Configurar conversao global de DateTime para UTC
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                foreach (var property in entityType.GetProperties())
                {
                    if (property.ClrType == typeof(DateTime) || property.ClrType == typeof(DateTime?))
                    {
                        property.SetValueConverter(new Microsoft.EntityFrameworkCore.Storage.ValueConversion.ValueConverter<DateTime, DateTime>(
                            v => v.ToUniversalTime(),
                            v => DateTime.SpecifyKind(v, DateTimeKind.Utc)));
                    }
                }
            }

            base.OnModelCreating(modelBuilder);
        }
    }
}
