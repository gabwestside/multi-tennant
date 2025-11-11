using MarketMultiTenant.Domain.Entities;
using MarketMultiTenant.Domain.Repositories;
using MarketMultiTenant.Infrastructure.Data.Settings;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace MarketMultiTenant.Infrastructure.Data.Seeders
{
    public class RoleSeeder : BaseSeeder
    {
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ConfigurationSettings _configurationSettings;
        private readonly IUserTenantRepository _userTenantRepository;
        private readonly IPasswordHasher<ApplicationUser> _passwordHasher;

        public RoleSeeder(
            RoleManager<ApplicationRole> roleManager,
            UserManager<ApplicationUser> userManager,
            IUserTenantRepository userTenantRepository,
            IPasswordHasher<ApplicationUser> passwordHasher,
            IConfiguration configuration,
            ILogger<RoleSeeder> logger)
            : base(logger)
        {
            _passwordHasher = passwordHasher;
            _userTenantRepository = userTenantRepository;
            _roleManager = roleManager;
            _userManager = userManager;
            _configurationSettings = configuration.GetSection("ConfigurationSettings").Get<ConfigurationSettings>() ?? new ConfigurationSettings();
        }

        public async Task SeedRolesAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Verificando roles padrão...");

                foreach (var roleName in UserRoles.AllRoles)
                {
                    if (!await _roleManager.RoleExistsAsync(roleName))
                    {
                        var role = new ApplicationRole
                        {
                            Name = roleName,
                            Description = UserRoles.RoleDescriptions[roleName],
                        };

                        var result = await _roleManager.CreateAsync(role);

                        if (result.Succeeded)
                        {
                            _logger.LogInformation("Role '{RoleName}' criada com sucesso.", roleName);
                        }
                        else
                        {
                            _logger.LogError("Falha ao criar role '{RoleName}': {Errors}",
                                roleName, string.Join(", ", result.Errors.Select(e => e.Description)));
                        }
                    }
                    else
                    {
                        _logger.LogInformation("Role '{RoleName}' já existe.", roleName);
                    }
                }

                // Criar usuário admin padrão se não existir
                await CreateDefaultAdminUserAsync();

                _logger.LogInformation("Inicialização de roles concluída.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao inicializar roles.");
                throw;
            }
        }

        private async Task CreateDefaultAdminUserAsync()
        {
            string adminEmail = _configurationSettings.DefaultAdminEmail;
            string adminPassword = _configurationSettings.DefaultAdminPassword;

            _logger.LogInformation("Verificando se usuário admin padrão já existe...");

            var existingAdmin = await _userManager.FindByEmailAsync(adminEmail);
            if (existingAdmin != null)
            {
                _logger.LogInformation("Usuário admin padrão já existe.");
                return;
            }

            _logger.LogInformation("Criando usuário admin padrão...");

            existingAdmin = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FirstName = "System",
                LastName = "Administrator",
            };

            var result = await _userManager.CreateAsync(existingAdmin, adminPassword);

            if (result.Succeeded)
            {
                _logger.LogInformation("Usuário admin criado com sucesso. Atribuindo role Admin...");

                var roleResult = await _userManager.AddToRoleAsync(existingAdmin, UserRoles.Admin);

                if (roleResult.Succeeded)
                {
                    _logger.LogInformation("Usuário admin padrão criado com sucesso e role atribuída.");
                }
                else
                {
                    _logger.LogError("Falha ao atribuir role Admin: {Errors}",
                        string.Join(", ", roleResult.Errors.Select(e => e.Description)));
                }

                var existingUserTenant = await _userTenantRepository.GetByUserAndTenantAsync(existingAdmin.Id, null);

                if (existingUserTenant == null)
                {
                    var passwordHash = _passwordHasher.HashPassword(existingAdmin, adminPassword);

                    var userTenant = new UserTenant
                    {
                        ApplicationUserId = existingAdmin.Id,
                        TenantId = null,
                        PasswordHash = passwordHash,
                        Role = UserRoles.Admin,
                        IsActive = true
                    };

                    await _userTenantRepository.AddAsync(userTenant);

                    _logger.LogInformation("UserTenant criado: {Email} no tenant {TenantId} ({Role})",
                        existingAdmin.Email, string.Empty, UserRoles.Admin);
                }
            }
            else
            {
                _logger.LogError("Falha ao criar usuário admin padrão: {Errors}",
                    string.Join(", ", result.Errors.Select(e => e.Description)));
            }
        }
    }
}
