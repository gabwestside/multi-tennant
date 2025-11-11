using Bogus;
using MarketMultiTenant.Domain.Entities;
using MarketMultiTenant.Domain.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging; 

namespace MarketMultiTenant.Infrastructure.Data.Seeders
{
    public class UserSeeder : BaseSeeder
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ITenantRepository _tenantRepository;
        private readonly MasterDbContext _context;
        private readonly IPasswordHasher<ApplicationUser> _passwordHasher;

        public UserSeeder(
            UserManager<ApplicationUser> userManager,
            ITenantRepository tenantRepository,
            MasterDbContext context,
            IPasswordHasher<ApplicationUser> passwordHasher,
            ILogger<UserSeeder> logger)
            : base(logger)
        {
            _userManager = userManager;
            _tenantRepository = tenantRepository;
            _context = context;
            _passwordHasher = passwordHasher;
        }

        public async Task SeedUsersAsync(string tenantId, int userCount = 10, CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Iniciando seed de usuários para tenant {TenantId}", tenantId);

                // Buscar tenant
                var tenant = await _tenantRepository.GetByIdentifierAsync(tenantId);
                if (tenant == null)
                {
                    _logger.LogError("Tenant {TenantId} não encontrado", tenantId);
                    return;
                }

                // Configurar seed para dados reproduzíveis por tenant
                Randomizer.Seed = new Random(GenerateSeedValue(tenantId));

                var roles = new[] { UserRoles.Manager, UserRoles.Employee, UserRoles.Customer };
                var userFaker = new Faker<ApplicationUser>("pt_BR")
                    .CustomInstantiator(f => new ApplicationUser
                    {
                        UserName = f.Internet.Email(),
                        Email = f.Internet.Email(),
                        FirstName = f.Name.FirstName(),
                        LastName = f.Name.LastName(),
                        IsActive = f.Random.Bool(0.9f), // 90% de chance de estar ativo
                        Identifier = Guid.NewGuid(),
                        EmailConfirmed = true
                    });

                var users = userFaker.Generate(userCount);

                var createdUsers = 0;
                foreach (var user in users)
                {
                    // Verificar se o email já existe
                    if (string.IsNullOrEmpty(user.Email))
                        continue;

                    var existingUser = await _userManager.FindByEmailAsync(user.Email);

                    // Se usuário não existe, criar
                    if (existingUser == null)
                    {
                        var result = await _userManager.CreateAsync(user);
                        if (!result.Succeeded)
                        {
                            _logger.LogWarning("Falha ao criar usuário {Email}: {Errors}",
                                user.Email, string.Join(", ", result.Errors.Select(e => e.Description)));
                            continue;
                        }
                        existingUser = user;
                    }

                    // Verificar se já existe UserTenant para este tenant
                    var existingUserTenant = await _context.UserTenants
                        .FirstOrDefaultAsync(ut => ut.ApplicationUserId == existingUser.Id && ut.TenantId == tenant.Id);

                    if (existingUserTenant != null)
                        continue; // Usuário já tem acesso a este tenant

                    // Criar senha padrão para usuários de teste
                    var password = "Teste@123!";
                    var passwordHash = _passwordHasher.HashPassword(existingUser, password);

                    // Atribuir role aleatória
                    var randomRole = Randomizer.Seed.Next(roles.Length);

                    // Criar UserTenant (relacionamento com senha e role específicas)
                    var userTenant = new UserTenant
                    {
                        ApplicationUserId = existingUser.Id,
                        TenantId = tenant.Id,
                        PasswordHash = passwordHash,
                        Role = roles[randomRole],
                        IsActive = true
                    };

                    _context.UserTenants.Add(userTenant);
                    await _context.SaveChangesAsync(cancellationToken);

                    createdUsers++;
                    _logger.LogInformation("UserTenant criado: {Email} no tenant {TenantId} ({Role})",
                        existingUser.Email, tenant.Identifier, roles[randomRole]);
                }

                _logger.LogInformation("{Count} usuários criados para tenant {TenantId}", createdUsers, tenantId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao fazer seed de usuários para tenant {TenantId}", tenantId);
                throw;
            }
        }

        public async Task SeedUsersForAllTenantsAsync(int userCount = 10, CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Iniciando seed de usuários para todos os tenants");

                var tenants = await _tenantRepository.GetAllAsync();
                foreach (var tenant in tenants)
                {
                    await SeedUsersAsync(tenant.Identifier.ToString(), userCount, cancellationToken);
                }

                _logger.LogInformation("Seed de usuários concluído para todos os tenants");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao fazer seed de usuários para todos os tenants");
                throw;
            }
        }
    }
}
