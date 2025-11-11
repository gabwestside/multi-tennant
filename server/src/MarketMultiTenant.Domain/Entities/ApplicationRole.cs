using Microsoft.AspNetCore.Identity;

namespace MarketMultiTenant.Domain.Entities
{
    public class ApplicationRole : IdentityRole<long>, IBaseApplication
    {
        public Guid Identifier { get; set; } = Guid.NewGuid();
        public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
        public DateTime? DataAtualizacao { get; set; } = DateTime.UtcNow;
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;
    }
}