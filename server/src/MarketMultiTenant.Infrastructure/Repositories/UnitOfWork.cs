using MarketMultiTenant.Domain.Repositories;
using MarketMultiTenant.Infrastructure.Data;

namespace MarketMultiTenant.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly TenantDbContext _context;
        private IProdutoRepository? _produtos;
        private IClienteRepository? _clientes;
        private IPedidoRepository? _pedidos;
        private bool _schemaEnsured = false;

        public UnitOfWork(TenantDbContext context)
        {
            _context = context;
            System.Console.WriteLine($"[UnitOfWork] CRIADO - Context Instance: {context.InstanceId} | Schema: {context.SchemaName}");
        }

        // CRÍTICO: Garante que o schema está configurado antes de qualquer operação
        private async Task EnsureSchemaConfiguredAsync()
        {
            if (!_schemaEnsured)
            {
                System.Console.WriteLine($"[UnitOfWork] EnsureSchemaConfiguredAsync - Context Instance: {_context.InstanceId} | Schema: {_context.SchemaName}");
                await _context.EnsureSchemaAsync();
                _schemaEnsured = true;
            }
        }

        public IProdutoRepository Produtos
        {
            get
            {
                EnsureSchemaConfiguredAsync().GetAwaiter().GetResult();
                return _produtos ??= new ProdutoRepository(_context);
            }
        }

        public IClienteRepository Clientes
        {
            get
            {
                EnsureSchemaConfiguredAsync().GetAwaiter().GetResult();
                return _clientes ??= new ClienteRepository(_context);
            }
        }

        public IPedidoRepository Pedidos
        {
            get
            {
                EnsureSchemaConfiguredAsync().GetAwaiter().GetResult();
                return _pedidos ??= new PedidoRepository(_context);
            }
        }

        public async Task<int> CommitAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }

        public Task RollbackAsync(CancellationToken cancellationToken = default)
        {
            foreach (var entry in _context.ChangeTracker.Entries())
            {
                entry.State = Microsoft.EntityFrameworkCore.EntityState.Detached;
            }
            return Task.CompletedTask;
        }

        public void Dispose()
        {
            _context.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
