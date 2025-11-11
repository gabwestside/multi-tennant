using MarketMultiTenant.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MarketMultiTenant.Infrastructure.Data.Configurations
{
    public class ApplicationRoleClaimConfiguration : BaseApplicationConfiguration<ApplicationRoleClaim>
    {
        public ApplicationRoleClaimConfiguration() : base("aspnetroleclaims")
        {
        }

        public override void Configure(EntityTypeBuilder<ApplicationRoleClaim> builder)
        {
            base.Configure(builder);

            builder.Property(rc => rc.RoleId).HasColumnName("role_id");
            builder.Property(rc => rc.ClaimType).HasColumnName("claim_type");
            builder.Property(rc => rc.ClaimValue).HasColumnName("claim_value");
        }
    }
}
