namespace MarketMultiTenant.Infrastructure.Data.Settings
{
    public class ConfigurationSettings
    {
        public string DefaultAdminEmail { get; set; }
        public string DefaultAdminPassword { get; set; }
        public string DefaultTenantName { get; set; } = string.Empty;
        public string DefaultTenantIdentifier { get; set; } = string.Empty;
    }
}
