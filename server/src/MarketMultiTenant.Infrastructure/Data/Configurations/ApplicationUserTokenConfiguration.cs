using MarketMultiTenant.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MarketMultiTenant.Infrastructure.Data.Configurations
{
    public class ApplicationUserTokenConfiguration : BaseApplicationConfiguration<ApplicationUserToken>
    {
        public ApplicationUserTokenConfiguration() : base("aspnetusertokens")
        {
        }

        public override void Configure(EntityTypeBuilder<ApplicationUserToken> builder)
        {
            base.Configure(builder);

            builder.HasKey(ut => new { ut.UserId, ut.LoginProvider, ut.Name });

            builder.Property(ut => ut.UserId).HasColumnName("user_id");
            builder.Property(ut => ut.LoginProvider).HasColumnName("login_provider");
            builder.Property(ut => ut.Name).HasColumnName("name");
            builder.Property(ut => ut.Value).HasColumnName("value");
        }
    }
}
