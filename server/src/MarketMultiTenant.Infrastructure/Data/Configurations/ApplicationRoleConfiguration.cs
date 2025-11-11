using MarketMultiTenant.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MarketMultiTenant.Infrastructure.Data.Configurations
{
    public class ApplicationRoleConfiguration : BaseApplicationConfiguration<ApplicationRole>
    {
        public ApplicationRoleConfiguration() : base("aspnetroles")
        {
        }

        public override void Configure(EntityTypeBuilder<ApplicationRole> builder)
        {
            base.Configure(builder);

            builder.Property(r => r.Name)
                .HasColumnName("name")
                .IsRequired()
                .HasMaxLength(256);

            builder.Property(r => r.NormalizedName)
                .HasColumnName("normalized_name")
                .HasMaxLength(256);

            builder.Property(r => r.ConcurrencyStamp)
                .HasColumnName("concurrency_stamp");

            builder.Property(r => r.Description)
                .HasColumnName("description")
                .HasMaxLength(500);

            builder.HasIndex(r => r.NormalizedName)
                .IsUnique()
                .HasDatabaseName("idx_roles_normalized_name");
        }
    }
}
