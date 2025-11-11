using MarketMultiTenant.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MarketMultiTenant.Infrastructure.Data.Configurations
{
    public class ApplicationUserConfiguration : BaseApplicationConfiguration<ApplicationUser>
    {
        public ApplicationUserConfiguration() : base("aspnetusers")
        {
        }

        public override void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {
            base.Configure(builder);

            builder.Property(u => u.FirstName)
                .HasColumnName("first_name")
                .HasMaxLength(100);

            builder.Property(u => u.LastName)
                .HasColumnName("last_name")
                .HasMaxLength(100);

            builder.Property(u => u.IsActive)
                .HasColumnName("is_active")
                .IsRequired()
                .HasDefaultValue(true);

            // Campos herdados do IdentityUser
            builder.Property(u => u.UserName).HasColumnName("username").HasMaxLength(256);
            builder.Property(u => u.NormalizedUserName).HasColumnName("normalized_username").HasMaxLength(256);
            builder.Property(u => u.Email).HasColumnName("email").HasMaxLength(256);
            builder.Property(u => u.NormalizedEmail).HasColumnName("normalized_email").HasMaxLength(256);
            builder.Property(u => u.PasswordHash).HasColumnName("password_hash");
            builder.Property(u => u.SecurityStamp).HasColumnName("security_stamp");
            builder.Property(u => u.ConcurrencyStamp).HasColumnName("concurrency_stamp");
            builder.Property(u => u.PhoneNumber).HasColumnName("phone_number");
            builder.Property(u => u.PhoneNumberConfirmed).HasColumnName("phone_number_confirmed");
            builder.Property(u => u.TwoFactorEnabled).HasColumnName("two_factor_enabled");
            builder.Property(u => u.LockoutEnd).HasColumnName("lockout_end");
            builder.Property(u => u.LockoutEnabled).HasColumnName("lockout_enabled");
            builder.Property(u => u.AccessFailedCount).HasColumnName("access_failed_count");

            // Índices

            builder.HasIndex(u => u.NormalizedUserName)
                .IsUnique()
                .HasDatabaseName("idx_users_normalized_username");

            builder.HasIndex(u => u.NormalizedEmail)
                .HasDatabaseName("idx_users_normalized_email");

            // Relacionamento com UserTenants
            builder.HasMany(u => u.UserTenants)
                .WithOne(ut => ut.ApplicationUser)
                .HasForeignKey(ut => ut.ApplicationUserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
