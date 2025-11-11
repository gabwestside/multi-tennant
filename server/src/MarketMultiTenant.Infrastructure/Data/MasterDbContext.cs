using MarketMultiTenant.Domain.Entities;
using MarketMultiTenant.Infrastructure.Data.Configurations;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace MarketMultiTenant.Infrastructure.Data
{
    public class MasterDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, long, ApplicationUserClaim, ApplicationUserRole, ApplicationUserLogin, ApplicationRoleClaim, ApplicationUserToken>
    {
        public MasterDbContext(DbContextOptions<MasterDbContext> options) : base(options)
        {
        }

        // DbSets explícitos (opcional, mas útil para consultas diretas)
        public DbSet<ApplicationUser> Users => Set<ApplicationUser>();
        public DbSet<ApplicationRole> Roles => Set<ApplicationRole>();
        public DbSet<ApplicationUserClaim> UserClaims => Set<ApplicationUserClaim>();
        public DbSet<ApplicationUserRole> UserRoles => Set<ApplicationUserRole>();
        public DbSet<ApplicationUserLogin> UserLogins => Set<ApplicationUserLogin>();
        public DbSet<ApplicationUserToken> UserTokens => Set<ApplicationUserToken>();
        public DbSet<ApplicationRoleClaim> RoleClaims => Set<ApplicationRoleClaim>();

        public DbSet<Tenant> Tenants => Set<Tenant>();
        public DbSet<UserTenant> UserTenants => Set<UserTenant>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("public");

            // Configurações das entidades do domínio
            modelBuilder.ApplyConfiguration(new TenantConfiguration());
            modelBuilder.ApplyConfiguration(new UserTenantConfiguration());

            // Aplica as configurações personalizadas
            modelBuilder.ApplyConfiguration(new ApplicationUserConfiguration());
            modelBuilder.ApplyConfiguration(new ApplicationRoleConfiguration());
            modelBuilder.ApplyConfiguration(new ApplicationUserRoleConfiguration());
            modelBuilder.ApplyConfiguration(new ApplicationUserClaimConfiguration());
            modelBuilder.ApplyConfiguration(new ApplicationUserLoginConfiguration());
            modelBuilder.ApplyConfiguration(new ApplicationUserTokenConfiguration());
            modelBuilder.ApplyConfiguration(new ApplicationRoleClaimConfiguration());

            // Configurações do Identity
            base.OnModelCreating(modelBuilder);
        }
    }

}
