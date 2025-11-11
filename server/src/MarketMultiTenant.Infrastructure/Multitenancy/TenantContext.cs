namespace MarketMultiTenant.Infrastructure.Multitenancy
{
    public class TenantContext : ITenantContext
    {
        private string? _tenantId;

        public string? TenantId => _tenantId;

        public void SetTenant(string tenantId)
        {
            if (string.IsNullOrWhiteSpace(tenantId))
                throw new ArgumentException("TenantId não pode ser vazio", nameof(tenantId));

            _tenantId = tenantId;
        }

        public void ClearTenant()
        {
            _tenantId = null;
        }
    }
}
