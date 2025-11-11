using MarketMultiTenant.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MarketMultiTenant.Infrastructure.Data.Configurations
{
    public class ApplicationUserClaimConfiguration : BaseApplicationConfiguration<ApplicationUserClaim>
    {
        public ApplicationUserClaimConfiguration() : base("aspnetuserclaims")
        {
        }

        public override void Configure(EntityTypeBuilder<ApplicationUserClaim> builder)
        {
            base.Configure(builder);

            builder.Property(uc => uc.UserId).HasColumnName("user_id");
            builder.Property(uc => uc.ClaimType).HasColumnName("claim_type");
            builder.Property(uc => uc.ClaimValue).HasColumnName("claim_value");
        }
    }
}
