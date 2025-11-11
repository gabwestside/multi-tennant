using MarketMultiTenant.Domain.Entities;
using MarketMultiTenant.Domain.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace MarketMultiTenant.Infrastructure.Multitenancy
{
    public class TenantResolver : ITenantResolver
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly ITenantRepository _tenantRepository;
        private readonly IConfiguration _configuration;

        public TenantResolver(ITenantRepository tenantRepository,
            UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager,
            IConfiguration configuration)
        {
            _tenantRepository = tenantRepository;
            _configuration = configuration;
            _roleManager = roleManager;
            _userManager = userManager;
        }

        public async Task<Tenant?> ResolverTenantAsync(string identificador, CancellationToken cancellationToken = default)
        {
            var tenant = await _tenantRepository.GetByTenantIdentifierAsync(identificador, cancellationToken);

            if (tenant == null || !tenant.Ativo)
                return null;

            return tenant;
        }

        public async Task<bool> ValidateUserTenant(string identificador, Guid userIdentifier, CancellationToken cancellationToken = default)
        {
            var tenant = await _tenantRepository.GetByTenantIdentifierAsync(identificador, cancellationToken);

            if (tenant == null || !tenant.Ativo)
                return false;

            // Buscar usuário e verificar se tem acesso ao tenant através da tabela UserTenant
            var user = await _userManager.Users
                .Include(u => u.UserTenants)
                .FirstOrDefaultAsync(u => u.Identifier == userIdentifier, cancellationToken);

            if (user == null || !user.IsActive)
                return false;

            // Verificar se o usuário tem acesso ao tenant específico
            var hasAccessToTenant = user.UserTenants.Any(ut =>
                ut.TenantId == tenant.Id && ut.IsActive);

            return hasAccessToTenant;
        }

        public async Task<string> CriarSchemaAsync(string schemaName, CancellationToken cancellationToken = default)
        {
            ValidarSchemaName(schemaName);

            var connectionString = _configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string não configurada");

            await using var connection = new NpgsqlConnection(connectionString);
            await connection.OpenAsync(cancellationToken);

            await using var command = connection.CreateCommand();
            command.CommandText = $"CREATE SCHEMA IF NOT EXISTS {schemaName}";
            await command.ExecuteNonQueryAsync(cancellationToken);

            return schemaName;
        }

        public async Task EnsureSchemaExistsAsync(string schemaName, CancellationToken cancellationToken = default)
        {
            ValidarSchemaName(schemaName);

            var connectionString = _configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string não configurada");

            await using var connection = new NpgsqlConnection(connectionString);
            await connection.OpenAsync(cancellationToken);

            await using var command = connection.CreateCommand();
            command.CommandText = @"
            SELECT EXISTS (
                SELECT 1 
                FROM information_schema.schemata 
                WHERE schema_name = @schemaName
            )";
            command.Parameters.AddWithValue("schemaName", schemaName);

            var exists = (bool?)await command.ExecuteScalarAsync(cancellationToken);

            if (exists != true)
            {
                await CriarSchemaAsync(schemaName, cancellationToken);
            }
        }

        private static void ValidarSchemaName(string schemaName)
        {
            if (string.IsNullOrWhiteSpace(schemaName))
                throw new ArgumentException("Schema name não pode ser vazio", nameof(schemaName));

            if (!System.Text.RegularExpressions.Regex.IsMatch(schemaName, @"^[a-z_][a-z0-9_]*$"))
                throw new ArgumentException("Schema name inválido", nameof(schemaName));
        }
    }
}
