using MarketMultiTenant.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MarketMultiTenant.Infrastructure.Data.Configurations
{
    public class UserTenantConfiguration : BaseEntityConfiguration<UserTenant>
    {
        public UserTenantConfiguration() : base("user_tenants", "public")
        {
        }

        public override void Configure(EntityTypeBuilder<UserTenant> builder)
        {
            base.Configure(builder);

            builder.Property(ut => ut.ApplicationUserId)
                .HasColumnName("application_user_id")
                .IsRequired();

            builder.Property(ut => ut.TenantId)
                .HasColumnName("tenant_id");

            builder.Property(ut => ut.PasswordHash)
                .HasColumnName("password_hash")
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(ut => ut.Role)
                .HasColumnName("role")
                .IsRequired()
                .HasMaxLength(50)
                .HasDefaultValue(UserRoles.Customer);

            builder.Property(ut => ut.IsActive)
                .HasColumnName("is_active")
                .IsRequired()
                .HasDefaultValue(true);

            builder.Property(ut => ut.LastLoginAt)
                .HasColumnName("last_login_at");

            // Relacionamentos
            builder.HasOne(ut => ut.ApplicationUser)
                .WithMany(u => u.UserTenants)
                .HasForeignKey(ut => ut.ApplicationUserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(ut => ut.Tenant)
                .WithMany()
                .HasForeignKey(ut => ut.TenantId)
                .OnDelete(DeleteBehavior.Cascade);

            // Índice composto para garantir que um usuário não tenha duplicatas no mesmo tenant
            builder.HasIndex(ut => new { ut.ApplicationUserId, ut.TenantId })
                .IsUnique()
                .HasDatabaseName("ix_user_tenants_user_tenant");

            // Índice para buscar por tenant
            builder.HasIndex(ut => ut.TenantId)
                .HasDatabaseName("ix_user_tenants_tenant_id");

            // Índice para buscar por role
            builder.HasIndex(ut => ut.Role)
                .HasDatabaseName("ix_user_tenants_role");
        }
    }
}
