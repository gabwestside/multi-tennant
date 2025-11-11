using MarketMultiTenant.Domain.Repositories;
using MarketMultiTenant.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;


namespace MarketMultiTenant.Infrastructure.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly TenantDbContext Context;
        protected readonly DbSet<T> DbSet;

        public Repository(TenantDbContext context)
        {
            Context = context;
            DbSet = context.Set<T>();
            System.Console.WriteLine($"[Repository<{typeof(T).Name}>] CRIADO - Context Instance: {context.InstanceId} | Schema: {context.SchemaName}");
        }

        public virtual async Task<T?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
        {
            System.Console.WriteLine($"[Repository<{typeof(T).Name}>] GetByIdAsync - Context Instance: {Context.InstanceId} | Schema: {Context.SchemaName}");
            return await DbSet.FindAsync(new object[] { id }, cancellationToken);
        }

        public virtual async Task<T?> GetByIdentifierAsync(Guid identifier, CancellationToken cancellationToken = default)
        {
            System.Console.WriteLine($"[Repository<{typeof(T).Name}>] GetByIdentifierAsync - Context Instance: {Context.InstanceId} | Schema: {Context.SchemaName}");
            return await DbSet.FirstOrDefaultAsync(e => EF.Property<Guid>(e, "Identifier") == identifier, cancellationToken);
        }

        public virtual async Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            System.Console.WriteLine($"[Repository<{typeof(T).Name}>] GetAllAsync - Context Instance: {Context.InstanceId} | Schema: {Context.SchemaName}");
            // Agora que o cache de modelo do EF Core diferencia por schema (TenantModelCacheKeyFactory), podemos voltar ao LINQ puro
            var result = await DbSet
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            System.Console.WriteLine($"[Repository<{typeof(T).Name}>] GetAllAsync RETORNOU {result.Count()} itens - Schema: {Context.SchemaName}");
            return result;
        }

        public virtual async Task<T> AddAsync(T entity, CancellationToken cancellationToken = default)
        {
            await DbSet.AddAsync(entity, cancellationToken);
            return entity;
        }

        public virtual Task UpdateAsync(T entity, CancellationToken cancellationToken = default)
        {
            DbSet.Update(entity);
            return Task.CompletedTask;
        }

        public virtual Task DeleteAsync(T entity, CancellationToken cancellationToken = default)
        {
            DbSet.Remove(entity);
            return Task.CompletedTask;
        }
    }
}
