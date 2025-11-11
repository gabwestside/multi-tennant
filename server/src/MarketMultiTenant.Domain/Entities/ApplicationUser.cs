using Microsoft.AspNetCore.Identity;

namespace MarketMultiTenant.Domain.Entities
{
    /// <summary>
    /// Representa o usuário base identificado pelo email.
    /// Um usuário pode ter múltiplas credenciais (senhas) para diferentes tenants através da entidade UserTenant.
    /// </summary>
    public class ApplicationUser : IdentityUser<long>, IBaseApplication
    {
        public Guid Identifier { get; set; } = Guid.NewGuid();
        public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
        public DateTime? DataAtualizacao { get; set; }

        // Propriedades adicionais específicas do negócio
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public bool IsActive { get; set; } = true;

        // Coleção de relacionamentos com tenants
        // Um usuário pode ter múltiplas entradas, uma para cada tenant com senha e role específicas
        public ICollection<UserTenant> UserTenants { get; set; } = new List<UserTenant>();

        // Propriedade computada para nome completo
        public string FullName => $"{FirstName} {LastName}".Trim();

        // NOTA: TenantId e Tenant foram removidos pois agora a relação é através de UserTenant
        // Isso permite que o mesmo email tenha diferentes senhas em diferentes tenants
    }
}