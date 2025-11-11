using MarketMultiTenant.Application.DTOs.Auth;
using MarketMultiTenant.Domain.Entities;
using MarketMultiTenant.Domain.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace MarketMultiTenant.Application.Services
{
    public class UserManagementService : IUserManagementService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly ITenantRepository _tenantRepository;
        private readonly IUserTenantRepository _userTenantRepository;
        private readonly IPasswordHasher<ApplicationUser> _passwordHasher;

        public UserManagementService(
            UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager,
            ITenantRepository tenantRepository,
            IUserTenantRepository userTenantRepository,
            IPasswordHasher<ApplicationUser> passwordHasher)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _tenantRepository = tenantRepository;
            _userTenantRepository = userTenantRepository;
            _passwordHasher = passwordHasher;
        }

        public async Task<IEnumerable<UserListDto>> GetAllUsersAsync(string tenantId = null)
        {
            var users = await _userManager.Users
                .Include(u => u.UserTenants)
                .ThenInclude(ut => ut.Tenant)
                .Where(u => string.IsNullOrEmpty(tenantId) || u.UserTenants.Any(ut => ut.Tenant != null && ut.Tenant.TenantIdentifier.ToString() == tenantId))
                .ToListAsync();

            var result = new List<UserListDto>();

            foreach (var user in users)
            {
                // Para usuários com múltiplos tenants, retornar uma entrada para cada tenant
                if (user.UserTenants.Any())
                {
                    foreach (var userTenant in user.UserTenants)
                    {
                        result.Add(new UserListDto
                        {
                            Id = user.Id,
                            Identifier = user.Identifier,
                            Email = user.Email!,
                            FirstName = user.FirstName ?? string.Empty,
                            LastName = user.LastName ?? string.Empty,
                            FullName = user.FullName,
                            IsActive = userTenant.IsActive,
                            CreatedAt = user.DataCriacao,
                            Roles = new List<string> { userTenant.Role },
                            TenantIdentifier = userTenant.Tenant?.TenantIdentifier,
                            TenantName = userTenant.Tenant?.Nome
                        });
                    }
                }
                else
                {
                    // Usuário sem tenants associados
                    result.Add(new UserListDto
                    {
                        Id = user.Id,
                        Identifier = user.Identifier,
                        Email = user.Email!,
                        FirstName = user.FirstName ?? string.Empty,
                        LastName = user.LastName ?? string.Empty,
                        FullName = user.FullName,
                        IsActive = user.IsActive,
                        CreatedAt = user.DataCriacao,
                        Roles = new List<string>(),
                        TenantIdentifier = null,
                        TenantName = null
                    });
                }
            }

            return result;
        }

        public async Task<UserListDto?> GetUserByIdAsync(long userId)
        {
            var user = await _userManager.Users
                .Include(u => u.UserTenants)
                .ThenInclude(ut => ut.Tenant)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
                return null;

            var activeUserTenant = user.UserTenants.FirstOrDefault(ut => ut.IsActive);

            return new UserListDto
            {
                Id = user.Id,
                Identifier = user.Identifier,
                Email = user.Email!,
                FirstName = user.FirstName ?? string.Empty,
                LastName = user.LastName ?? string.Empty,
                FullName = user.FullName,
                IsActive = activeUserTenant?.IsActive ?? user.IsActive,
                CreatedAt = user.DataCriacao,
                Roles = user.UserTenants.Where(ut => ut.IsActive).Select(ut => ut.Role).ToList(),
                TenantIdentifier = activeUserTenant?.Tenant?.TenantIdentifier,
                TenantName = activeUserTenant?.Tenant?.Nome
            };
        }

        public async Task<UserListDto?> GetUserByIdentifierAsync(Guid userId, string tenantId = null)
        {
            var user = await _userManager.Users
                .Include(u => u.UserTenants)
                .ThenInclude(ut => ut.Tenant)
                .Where(u => u.UserTenants.Any(ut => ut.IsActive))
                .Where(u => string.IsNullOrEmpty(tenantId) || u.UserTenants.Any(ut => ut.Tenant != null && ut.Tenant.TenantIdentifier.ToString() == tenantId))
                .FirstOrDefaultAsync(u => u.Identifier == userId);

            if (user == null)
                return null;

            var activeUserTenant = user.UserTenants.FirstOrDefault(ut => ut.IsActive);

            return new UserListDto
            {
                Id = user.Id,
                Identifier = user.Identifier,
                Email = user.Email!,
                FirstName = user.FirstName ?? string.Empty,
                LastName = user.LastName ?? string.Empty,
                FullName = user.FullName,
                IsActive = activeUserTenant?.IsActive ?? user.IsActive,
                CreatedAt = user.DataCriacao,
                Roles = user.UserTenants.Where(ut => ut.IsActive).Select(ut => ut.Role).ToList(),
                TenantIdentifier = activeUserTenant?.Tenant?.TenantIdentifier,
                TenantName = activeUserTenant?.Tenant?.Nome
            };
        }

        public async Task<UserListDto?> CreateUserAsync(CreateUserRequestDto request, string tenantId = null)
        {
            // Verificar se o usuário já existe
            var existingUser = await _userManager.FindByEmailAsync(request.Email);
            
            ApplicationUser user;
            
            if (existingUser == null)
            {
                // Criar novo usuário
                user = new ApplicationUser
                {
                    UserName = request.Email,
                    Email = request.Email,
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    IsActive = request.IsActive,
                    Identifier = Guid.NewGuid()
                };

                // Criar usuário sem senha (será definida no UserTenant)
                var result = await _userManager.CreateAsync(user);

                if (!result.Succeeded)
                    return null;

                foreach (var roleRequest in request.Roles)
                {
                    var roleResult = await _userManager.AddToRoleAsync(user, UserRoles.Customer);

                    if (roleResult.Succeeded)
                    {
                    }
                    else
                    {

                    }
                }

            }
            else
            {
                user = existingUser;
            }

            // Buscar tenant se especificado
            Tenant? tenant = null;
            if (!string.IsNullOrEmpty(request.TenantIdentifier))
            {
                tenant = await _tenantRepository.GetByTenantIdentifierAsync(request.TenantIdentifier);

                if (tenant == null)
                    return null;

                if (!string.IsNullOrEmpty(tenantId) && tenant.TenantIdentifier != tenantId)
                    return null;
            }

            // Criar UserTenant com senha específica e role
            var role = request.Roles.FirstOrDefault() ?? "Customer";
            var passwordHash = _passwordHasher.HashPassword(user, request.Password);

            var userTenant = new UserTenant
            {
                ApplicationUserId = user.Id,
                TenantId = tenant?.Id,
                PasswordHash = passwordHash,
                Role = role,
                IsActive = true
            };

            await _userTenantRepository.AddAsync(userTenant);

            return await GetUserByIdAsync(user.Id);
        }

        public async Task<UserListDto?> UpdateUserAsync(Guid userId, UpdateUserRequestDto request, string tenantId = null)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.Identifier == userId);
            if (user == null)
                return null;

            // Verificar se o email já existe em outro usuário
            var existingUser = await _userManager.FindByEmailAsync(request.Email);
            if (existingUser != null && existingUser.Id != user.Id)
                return null;

            // Atualizar dados básicos do usuário
            user.UserName = request.Email;
            user.Email = request.Email;
            user.FirstName = request.FirstName;
            user.LastName = request.LastName;
            user.IsActive = request.IsActive;
            user.DataAtualizacao = DateTime.UtcNow;

            var updateResult = await _userManager.UpdateAsync(user);
            if (!updateResult.Succeeded)
                return null;

            // Se houver tenant especificado, atualizar o UserTenant correspondente
            if (!string.IsNullOrEmpty(request.TenantIdentifier))
            {
                if (!Guid.TryParse(request.TenantIdentifier, out var tenantGuid))
                    return null;

                var tenant = await _tenantRepository.GetByIdentifierAsync(tenantGuid);
                if (tenant == null)
                    return null;

                if (!string.IsNullOrEmpty(tenantId) && tenant.TenantIdentifier != tenantId)
                    return null;

                var userTenant = await _userTenantRepository.GetByUserAndTenantAsync(user.Id, tenant.Id);
                if (userTenant != null)
                {
                    // Atualizar role se especificada
                    if (request.Roles.Any())
                    {
                        userTenant.Role = request.Roles.First();
                        userTenant.AtualizarDataModificacao();
                        await _userTenantRepository.UpdateAsync(userTenant);
                    }
                }
            }

            return await GetUserByIdAsync(user.Id);
        }

        public async Task<bool> DeleteUserAsync(Guid userId, string tenantId = null)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.Identifier == userId);

            if (user == null)
                return false;

            if (!string.IsNullOrEmpty(tenantId))
            {
                var tenant = await _tenantRepository.GetByTenantIdentifierAsync(tenantId);
                if (tenant == null)
                    return false;

                if (!await _userTenantRepository.ExistsAsync(user.Id, tenant.Id))
                    return false;

                //Deletar apenas o UserTenant associado ao tenant especificado
                var userTenant = await _userTenantRepository.GetByUserAndTenantAsync(user.Id, tenant.Id);

                if (userTenant != null)
                {
                    await _userTenantRepository.DeleteAsync(userTenant.Id);
                }
            }
            else
            {
                // Deletar todos os UserTenants associados
                var userTenants = await _userTenantRepository.GetByUserIdAsync(user.Id);
                foreach (var userTenant in userTenants)
                {
                    await _userTenantRepository.DeleteAsync(userTenant.Id);
                }
            }

            // Deletar usuário
            var result = await _userManager.DeleteAsync(user);

            return result.Succeeded;
        }

        public async Task<bool> ActivateUserAsync(Guid userId, string tenantId = null)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.Identifier == userId);
            if (user == null)
                return false;

            if (!string.IsNullOrEmpty(tenantId))
            {
                var tenant = await _tenantRepository.GetByTenantIdentifierAsync(tenantId);

                if (tenant == null)
                    return false;

                if (!await _userTenantRepository.ExistsAsync(user.Id, tenant.Id))
                    return false;
            }

            user.IsActive = true;
            user.DataAtualizacao = DateTime.UtcNow;

            // Ativar todos os UserTenants
            var userTenants = await _userTenantRepository.GetByUserIdAsync(user.Id);
            foreach (var userTenant in userTenants)
            {
                userTenant.Ativar();
                userTenant.AtualizarDataModificacao();
                await _userTenantRepository.UpdateAsync(userTenant);
            }

            var result = await _userManager.UpdateAsync(user);
            return result.Succeeded;
        }

        public async Task<bool> DeactivateUserAsync(Guid userId, string tenantId = null)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(x => x.Identifier == userId);

            if (user == null)
                return false;

            if (!string.IsNullOrEmpty(tenantId))
            {
                var tenant = await _tenantRepository.GetByTenantIdentifierAsync(tenantId);

                if (tenant == null)
                    return false;

                if (!await _userTenantRepository.ExistsAsync(user.Id, tenant.Id))
                    return false;
            }

            user.IsActive = false;
            user.DataAtualizacao = DateTime.UtcNow;

            // Desativar todos os UserTenants
            var userTenants = await _userTenantRepository.GetByUserIdAsync(user.Id);
            foreach (var userTenant in userTenants)
            {
                userTenant.Desativar();
                userTenant.AtualizarDataModificacao();
                await _userTenantRepository.UpdateAsync(userTenant);
            }

            var result = await _userManager.UpdateAsync(user);
            return result.Succeeded;
        }

        public async Task<bool> AssignRoleToUserAsync(AssignRoleRequestDto request, string tenantId = null)
        {
            var user = await _userManager.FindByIdAsync(request.UserId.ToString());
            if (user == null)
                return false;

            if (!string.IsNullOrEmpty(tenantId))
            {
                var tenant = await _tenantRepository.GetByTenantIdentifierAsync(tenantId);

                if (tenant == null)
                    return false;

                if (!await _userTenantRepository.ExistsAsync(user.Id, tenant.Id))
                    return false;
            }

            var roleExists = await _roleManager.RoleExistsAsync(request.RoleName);
            if (!roleExists)
                return false;

            // No modelo multi-tenant, roles são atribuídas via UserTenant
            // Atualizar todos os UserTenants do usuário
            var userTenants = await _userTenantRepository.GetByUserIdAsync(user.Id);
            foreach (var userTenant in userTenants)
            {
                userTenant.Role = request.RoleName;
                userTenant.AtualizarDataModificacao();
                await _userTenantRepository.UpdateAsync(userTenant);
            }

            return true;
        }

        public async Task<bool> RemoveRoleFromUserAsync(RemoveRoleRequestDto request, string tenantId = null)
        {
            var user = await _userManager.FindByIdAsync(request.UserId.ToString());
            if (user == null)
                return false;

            if (!string.IsNullOrEmpty(tenantId))
            {
                var tenant = await _tenantRepository.GetByTenantIdentifierAsync(tenantId);

                if (tenant == null)
                    return false;

                if (!await _userTenantRepository.ExistsAsync(user.Id, tenant.Id))
                    return false;
            }

            // No modelo multi-tenant, remover role significa definir como "Customer" (padrão)
            var userTenants = await _userTenantRepository.GetByUserIdAsync(request.UserId);
            foreach (var userTenant in userTenants.Where(ut => ut.Role == request.RoleName))
            {
                userTenant.Role = "Customer";
                userTenant.AtualizarDataModificacao();
                await _userTenantRepository.UpdateAsync(userTenant);
            }

            return true;
        }

        public async Task<IEnumerable<string>> GetAllRolesAsync(string tenantId = null)
        {
            return await _roleManager.Roles
                .Where(r => r.IsActive)
                .Select(r => r.Name!)
                .ToListAsync();
        }

        public async Task<bool> CreateRoleAsync(string roleName, string? description = null, string tenantId = null)
        {
            if (await _roleManager.RoleExistsAsync(roleName))
                return false;

            var role = new ApplicationRole
            {
                Name = roleName,
                Description = description,
                Identifier = Guid.NewGuid()
            };

            var result = await _roleManager.CreateAsync(role);
            return result.Succeeded;
        }

        public async Task<IEnumerable<UserListDto>> GetUsersByTenantAsync(string tenantIdentifier)
        {
            if (string.IsNullOrEmpty(tenantIdentifier))
                return new List<UserListDto>();

            var tenant = await _tenantRepository.GetByTenantIdentifierAsync(tenantIdentifier);
            if (tenant == null)
                return new List<UserListDto>();

            var userTenants = await _userTenantRepository.GetByTenantIdAsync(tenant.Id);
            var result = new List<UserListDto>();

            foreach (var userTenant in userTenants.Where(ut => ut.IsActive))
            {
                var user = await _userManager.FindByIdAsync(userTenant.ApplicationUserId.ToString());
                if (user != null)
                {
                    result.Add(new UserListDto
                    {
                        Id = user.Id,
                        Identifier = user.Identifier,
                        Email = user.Email!,
                        FirstName = user.FirstName ?? string.Empty,
                        LastName = user.LastName ?? string.Empty,
                        FullName = user.FullName,
                        IsActive = userTenant.IsActive,
                        CreatedAt = user.DataCriacao,
                        Roles = new List<string> { userTenant.Role },
                        TenantIdentifier = tenant.TenantIdentifier,
                        TenantName = tenant.Nome
                    });
                }
            }

            return result;
        }

        public async Task<(IEnumerable<UserListDto> Items, int TotalCount)> GetPagedAsync(int pageNumber, int pageSize, string tenantId = null)
        {
            var users = await _userManager.Users
                .Include(u => u.UserTenants)
                .ThenInclude(ut => ut.Tenant)
                .Where(u => string.IsNullOrEmpty(tenantId) || u.UserTenants.Any(ut => ut.Tenant != null && ut.Tenant.TenantIdentifier.ToString() == tenantId))
                .OrderBy(u => u.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var totalCount = await _userManager.Users.CountAsync();

            var result = new List<UserListDto>();

            foreach (var user in users)
            {
                var activeUserTenant = user.UserTenants.FirstOrDefault(ut => ut.IsActive);
                
                result.Add(new UserListDto
                {
                    Id = user.Id,
                    Identifier = user.Identifier,
                    Email = user.Email!,
                    FirstName = user.FirstName ?? string.Empty,
                    LastName = user.LastName ?? string.Empty,
                    FullName = user.FullName,
                    IsActive = activeUserTenant?.IsActive ?? user.IsActive,
                    CreatedAt = user.DataCriacao,
                    Roles = user.UserTenants.Where(ut => ut.IsActive).Select(ut => ut.Role).ToList(),
                    TenantIdentifier = activeUserTenant?.Tenant?.TenantIdentifier,
                    TenantName = activeUserTenant?.Tenant?.Nome
                });
            }

            return (result, totalCount);
        }
    }
}
