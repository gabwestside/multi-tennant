using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace MarketMultiTenant.Infrastructure.Data
{
    /// <summary>
    /// Interceptor que garante que DateTime enviados ao PostgreSQL com "timestamp with time zone"
    /// estejam em UTC (DateTimeKind.Utc). Converte valores com Kind=Unspecified ou Local para Utc.
    /// </summary>
    public class UtcDateTimeSaveChangesInterceptor : SaveChangesInterceptor
    {
        private static DateTime ToUtc(DateTime value)
        {
            if (value.Kind == DateTimeKind.Utc)
                return value;

            // Trata Unspecified e Local convertendo para Utc
            return DateTime.SpecifyKind(value, DateTimeKind.Local).ToUniversalTime();
        }

        private static object? ConvertIfNeeded(object? value)
        {
            if (value is DateTime dt)
                return ToUtc(dt);

            if (value is DateTime?)
            {
                var ndt = (DateTime?)value;
                if (ndt.HasValue)
                    return ToUtc(ndt.Value);
                return null;
            }

            return value;
        }

        private static void NormalizeEntityDatesAndKeys(EntityEntry entry)
        {
            // Percorrer propriedades que sejam DateTime ou DateTime?
            foreach (var prop in entry.Properties)
            {
                if (prop.CurrentValue == null)
                    continue;

                // Normalizar DateTime
                var converted = ConvertIfNeeded(prop.CurrentValue);
                if (converted != null && !ReferenceEquals(converted, prop.CurrentValue))
                {
                    prop.CurrentValue = converted;
                }

                // Nota: não alteramos aqui chaves primárias long (ex.: setar para 0) porque isso pode
                // causar conflitos de IdentityMap se múltiplas entidades tiverem o mesmo valor.
                // A normalização de ids temporários é feita explicitamente no seeder (marcando a
                // propriedade como temporária) para evitar efeitos colaterais no ChangeTracker.
            }
        }

        public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
        {
            if (eventData.Context != null)
            {
                foreach (var entry in eventData.Context.ChangeTracker.Entries())
                {
                    if (entry.State == Microsoft.EntityFrameworkCore.EntityState.Added || entry.State == Microsoft.EntityFrameworkCore.EntityState.Modified)
                    {
                        NormalizeEntityDatesAndKeys(entry);
                    }
                }
            }

            return base.SavingChanges(eventData, result);
        }

        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
        {
            if (eventData.Context != null)
            {
                foreach (var entry in eventData.Context.ChangeTracker.Entries())
                {
                    if (entry.State == Microsoft.EntityFrameworkCore.EntityState.Added || entry.State == Microsoft.EntityFrameworkCore.EntityState.Modified)
                    {
                        NormalizeEntityDatesAndKeys(entry);
                    }
                }
            }

            return base.SavingChangesAsync(eventData, result, cancellationToken);
        }
    }
}
