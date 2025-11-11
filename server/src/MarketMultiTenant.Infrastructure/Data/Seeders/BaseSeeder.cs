using Microsoft.Extensions.Logging;

namespace MarketMultiTenant.Infrastructure.Data.Seeders
{
    public abstract class BaseSeeder
    {
        protected readonly ILogger _logger;

        protected BaseSeeder(ILogger logger)
        {
            _logger = logger;
        }

        protected int GenerateSeedValue(string tenantId)
        {
            var seedValue = 0;
            foreach (var c in tenantId)
            {
                seedValue = seedValue * 31 + c;
            }
            return seedValue;
        }
    }
}
