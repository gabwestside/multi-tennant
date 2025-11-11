using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace MarketMultiTenant.Infrastructure.Data
{
    // Garante que o EF Core construa um modelo separado por schema (tenant)
    public class TenantModelCacheKeyFactory : IModelCacheKeyFactory
    {
        public object Create(DbContext context)
        {
            Console.WriteLine($"[TenantModelCacheKeyFactory] Create");
            if (context is TenantDbContext tenantContext)
            {
                return (context.GetType(), tenantContext.SchemaName);
            }

            return context.GetType();
        }


        public object Create(DbContext context, bool designTime)
        {
            Console.WriteLine($"[TenantModelCacheKeyFactory] Create 2");
            if (context is TenantDbContext tenantContext)
            {
                // Inclui o schema na chave para evitar reutilizar o mesmo modelo entre tenants
                return (context.GetType(), tenantContext.SchemaName, designTime);
            }
            return (context.GetType(), designTime);
        }
    }
}
