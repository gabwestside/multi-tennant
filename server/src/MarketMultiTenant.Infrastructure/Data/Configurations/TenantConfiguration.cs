using MarketMultiTenant.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MarketMultiTenant.Infrastructure.Data.Configurations
{
    public class TenantConfiguration : BaseEntityConfiguration<Tenant>
    {
        public TenantConfiguration() : base("tenants")
        {
        }

        public override void Configure(EntityTypeBuilder<Tenant> builder)
        {
            base.Configure(builder);

            builder.Property(t => t.Nome)
                .HasColumnName("name")
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(t => t.SchemaName)
                .HasColumnName("schema_name")
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(t => t.Ativo)
                .HasColumnName("is_active")
                .IsRequired();

            builder.Property(e => e.TenantIdentifier)
                .HasColumnName("tenant_identifier")
                .IsRequired();

            builder.HasIndex(t => t.SchemaName)
                .IsUnique()
                .HasDatabaseName("idx_tenants_schema");

            builder.HasIndex(t => t.TenantIdentifier)
                .IsUnique()
                .HasDatabaseName("idx_tenants_identifier_schema");
        }
    }
}
