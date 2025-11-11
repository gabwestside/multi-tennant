using MarketMultiTenant.API.Initialization.Models;
using MarketMultiTenant.Domain.Entities;
using MarketMultiTenant.Domain.Repositories;
using Microsoft.AspNetCore.Identity;

namespace MarketMultiTenant.API.Initialization
{
    public class RoleInitializer
    {
        private readonly ILogger<RoleInitializer> _logger;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ConfigurationSettings _configurationSettings;
        private readonly IUserTenantRepository _userTenantRepository;
        private readonly IPasswordHasher<ApplicationUser> _passwordHasher;

        public RoleInitializer(
            RoleManager<ApplicationRole> roleManager,
            UserManager<ApplicationUser> userManager,
            IConfiguration configuration,
            IUserTenantRepository userTenantRepository,
            IPasswordHasher<ApplicationUser> passwordHasher,
            ILogger<RoleInitializer> logger)
        {
            _logger = logger;
            _roleManager = roleManager;
            _userManager = userManager;
            _passwordHasher = passwordHasher;
            _userTenantRepository = userTenantRepository;
            _configurationSettings = configuration.GetSection("ConfigurationSettings").Get<ConfigurationSettings>() ?? new ConfigurationSettings();
        }

        public async Task InitializeAsync(CancellationToken cancellationToken = default)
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
                            Description = UserRoles.RoleDescriptions[roleName]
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

                var roleResult = await _userManager.AddToRoleAsync(existingAdmin, "Admin");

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