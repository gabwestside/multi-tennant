using MarketMultiTenant.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MarketMultiTenant.Infrastructure.Data.Configurations
{
    public class ApplicationUserLoginConfiguration : BaseApplicationConfiguration<ApplicationUserLogin>
    {
        public ApplicationUserLoginConfiguration() : base("aspnetuserlogins")
        {
        }

        public override void Configure(EntityTypeBuilder<ApplicationUserLogin> builder)
        {
            base.Configure(builder);

            builder.HasKey(ul => new { ul.LoginProvider, ul.ProviderKey });

            builder.Property(ul => ul.LoginProvider).HasColumnName("login_provider");
            builder.Property(ul => ul.ProviderKey).HasColumnName("provider_key");
            builder.Property(ul => ul.ProviderDisplayName).HasColumnName("provider_display_name");
            builder.Property(ul => ul.UserId).HasColumnName("user_id");
        }
    }
}
