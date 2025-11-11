namespace MarketMultiTenant.Domain.Entities
{
    /// <summary>
    /// Define as roles do sistema.
    /// 
    /// IMPORTANTE: 
    /// - Admin: Role GLOBAL, não está vinculada a nenhum tenant (TenantId = null)
    /// - AdminTenant, Manager, Employee, Customer: Roles ESPECÍFICAS por tenant
    /// 
    /// Um usuário com o mesmo email pode ter diferentes roles em diferentes tenants.
    /// Exemplo: user@email.com pode ser Manager no Tenant A e Customer no Tenant B
    /// </summary>
    public static class UserRoles
    {
        /// <summary>
        /// Administrador Global - Acesso total ao sistema, não vinculado a nenhum tenant específico
        /// </summary>
        public const string Admin = "Admin";
        
        /// <summary>
        /// Administrador do Tenant - Acesso total dentro do contexto de um tenant específico
        /// </summary>
        public const string AdminTenant = "AdminTenant";
        
        /// <summary>
        /// Gerente - Permissões administrativas limitadas dentro de um tenant
        /// </summary>
        public const string Manager = "Manager";
        
        /// <summary>
        /// Funcionário - Acesso básico ao sistema dentro de um tenant
        /// </summary>
        public const string Employee = "Employee";
        
        /// <summary>
        /// Cliente - Acesso limitado aos próprios dados dentro de um tenant
        /// </summary>
        public const string Customer = "Customer";

        public static readonly IReadOnlyList<string> AllRoles = new List<string>
        {
            Admin,
            AdminTenant,
            Manager,
            Employee,
            Customer
        };

        /// <summary>
        /// Roles que são específicas de tenant (requerem TenantId)
        /// </summary>
        public static readonly IReadOnlyList<string> TenantSpecificRoles = new List<string>
        {
            AdminTenant,
            Manager,
            Employee,
            Customer
        };

        /// <summary>
        /// Roles globais (não requerem TenantId)
        /// </summary>
        public static readonly IReadOnlyList<string> GlobalRoles = new List<string>
        {
            Admin
        };

        public static readonly IReadOnlyDictionary<string, string> RoleDescriptions = new Dictionary<string, string>
        {
            { Admin, "Administrador Global - acesso total ao sistema (não vinculado a tenant)" },
            { AdminTenant, "Administrador do Tenant - acesso total dentro do tenant específico" },
            { Manager, "Gerente - permissões administrativas limitadas dentro do tenant" },
            { Employee, "Funcionário - acesso básico ao sistema dentro do tenant" },
            { Customer, "Cliente - acesso limitado aos próprios dados dentro do tenant" }
        };

        /// <summary>
        /// Verifica se uma role é global (não requer tenant)
        /// </summary>
        public static bool IsGlobalRole(string role)
        {
            return GlobalRoles.Contains(role);
        }

        /// <summary>
        /// Verifica se uma role requer tenant
        /// </summary>
        public static bool RequiresTenant(string role)
        {
            return TenantSpecificRoles.Contains(role);
        }
    }
}