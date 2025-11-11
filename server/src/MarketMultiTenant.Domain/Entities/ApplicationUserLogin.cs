using Microsoft.AspNetCore.Identity;

namespace MarketMultiTenant.Domain.Entities
{
    public class ApplicationUserLogin : IdentityUserLogin<long>, IBaseApplication
    {
        public long Id { get; set; }
        public Guid Identifier { get; set; } = Guid.NewGuid();
        public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
        public DateTime? DataAtualizacao { get; set; } = DateTime.UtcNow;
    }
}
