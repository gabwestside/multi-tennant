namespace MarketMultiTenant.Infrastructure.Multitenancy
{
    public interface ITenantContext
    {
        string? TenantId { get; }
        void SetTenant(string tenantId);
        void ClearTenant();
    }
}
