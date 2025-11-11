namespace MarketMultiTenant.Domain.Entities
{
    /// <summary>
    /// Representa a relação entre um usuário e um tenant, incluindo a senha específica para aquele tenant.
    /// Permite que o mesmo email tenha senhas diferentes em diferentes tenants.
    /// </summary>
    public class UserTenant : BaseEntity
    {
        public UserTenant() { }

        public UserTenant(long userId, long? tenantId, string role)
        {
            ApplicationUserId = userId;
            TenantId = tenantId;
            Role = role;
            IsActive = true;
        }

        public void Ativar() => IsActive = true;

        public void Desativar() => IsActive = false;


        // Relacionamento com ApplicationUser (representa o email)
        public long ApplicationUserId { get; set; }
        public ApplicationUser ApplicationUser { get; set; } = null!;

        // Relacionamento com Tenant
        public long? TenantId { get; set; }
        public Tenant? Tenant { get; set; }

        // Hash da senha específica para este tenant
        public string PasswordHash { get; set; } = string.Empty;

        // Role específica neste tenant
        public string Role { get; set; } = UserRoles.Customer;

        // Propriedades de controle
        public bool IsActive { get; set; } = true;
        public DateTime? LastLoginAt { get; set; }

        // Para Admin global, TenantId será null
        public bool IsGlobalAdmin => TenantId == null && Role == UserRoles.Admin;
    }
}
