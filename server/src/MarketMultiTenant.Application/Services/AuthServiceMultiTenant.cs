using MarketMultiTenant.Application.DTOs.Auth;
using MarketMultiTenant.Domain.Entities;
using MarketMultiTenant.Domain.Repositories;
using MarketMultiTenant.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MarketMultiTenant.Application.Services
{
    public class AuthServiceMultiTenant : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IConfiguration _configuration;
        private readonly ITenantRepository _tenantRepository;
        private readonly MasterDbContext _context;
        private readonly IPasswordHasher<ApplicationUser> _passwordHasher;

        public AuthServiceMultiTenant(
            UserManager<ApplicationUser> userManager,
            IConfiguration configuration,
            ITenantRepository tenantRepository,
            MasterDbContext context,
            IPasswordHasher<ApplicationUser> passwordHasher)
        {
            _userManager = userManager;
            _configuration = configuration;
            _tenantRepository = tenantRepository;
            _context = context;
            _passwordHasher = passwordHasher;
        }

        public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request)
        {
            try
            {
                // Validar se as senhas coincidem
                if (request.Password != request.ConfirmPassword)
                {
                    return new AuthResponseDto
                    {
                        Success = false,
                        Message = "As senhas não coincidem."
                    };
                }

                // Determinar a role (padrão: Customer)
                var role = !string.IsNullOrEmpty(request.Role) ? request.Role : UserRoles.Customer;

                // Validar role
                if (!UserRoles.AllRoles.Contains(role))
                {
                    return new AuthResponseDto
                    {
                        Success = false,
                        Message = $"Role inválida: {role}"
                    };
                }

                // Validar regra: Admin não pode ter TenantIdentifier
                if (role == UserRoles.Admin && !string.IsNullOrEmpty(request.TenantIdentifier))
                {
                    return new AuthResponseDto
                    {
                        Success = false,
                        Message = "Admin global não deve ter tenant associado."
                    };
                }

                // Validar regra: Outras roles DEVEM ter TenantIdentifier
                if (role != UserRoles.Admin && string.IsNullOrEmpty(request.TenantIdentifier))
                {
                    return new AuthResponseDto
                    {
                        Success = false,
                        Message = $"Role {role} requer um tenant."
                    };
                }

                // Buscar ou criar ApplicationUser baseado no email
                var user = await _userManager.FindByEmailAsync(request.Email);
                bool isNewUser = user == null;

                if (isNewUser)
                {
                    // Criar novo usuário base
                    user = new ApplicationUser
                    {
                        UserName = request.Email,
                        Email = request.Email,
                        FirstName = request.FirstName,
                        LastName = request.LastName,
                        Identifier = Guid.NewGuid(),
                        EmailConfirmed = true // Simplificado, em produção deve confirmar email
                    };

                    var result = await _userManager.CreateAsync(user);

                    if (!result.Succeeded)
                    {
                        return new AuthResponseDto
                        {
                            Success = false,
                            Message = string.Join(", ", result.Errors.Select(e => e.Description))
                        };
                    }

                    var roleResult = await _userManager.AddToRoleAsync(user, role);

                    if (roleResult.Succeeded)
                    {
                    }
                    else
                    {

                    }
                }

                // Processar tenant (se aplicável)
                Tenant? tenant = null;
                if (!string.IsNullOrEmpty(request.TenantIdentifier))
                {
                    tenant = await _tenantRepository.GetByTenantIdentifierAsync(request.TenantIdentifier);
                    if (tenant == null)
                    {
                        // Cleanup se criou usuário novo
                        if (isNewUser) await _userManager.DeleteAsync(user!);
                        
                        return new AuthResponseDto
                        {
                            Success = false,
                            Message = "Tenant não encontrado."
                        };
                    }

                    if (!tenant.Ativo)
                    {
                        // Cleanup se criou usuário novo
                        if (isNewUser) await _userManager.DeleteAsync(user!);
                        
                        return new AuthResponseDto
                        {
                            Success = false,
                            Message = "Tenant inativo."
                        };
                    }
                }

                // Verificar se já existe UserTenant para este usuário e tenant
                var searchTenantId = tenant?.Id;
                var existingUserTenant = await _context.UserTenants
                    .FirstOrDefaultAsync(ut => 
                        ut.ApplicationUserId == user!.Id && 
                        ut.TenantId == searchTenantId);

                if (existingUserTenant != null)
                {
                    return new AuthResponseDto
                    {
                        Success = false,
                        Message = tenant != null 
                            ? $"Usuário já possui acesso ao tenant {tenant.Nome}."
                            : "Admin global já existe para este email."
                    };
                }

                // Criar UserTenant (relacionamento com senha e role específicas)
                var passwordHash = _passwordHasher.HashPassword(user!, request.Password);
                
                var userTenant = new UserTenant
                {
                    ApplicationUserId = user!.Id,
                    TenantId = tenant?.Id,
                    PasswordHash = passwordHash,
                    Role = role,
                    IsActive = true
                };

                _context.UserTenants.Add(userTenant);
                await _context.SaveChangesAsync();

                // Buscar informações completas para retorno
                var userInfo = await GetUserInfoAsync(user.Identifier, tenant?.TenantIdentifier);

                // Gerar token JWT
                var token = GenerateJwtToken(user, userTenant, tenant);

                return new AuthResponseDto
                {
                    Success = true,
                    Message = isNewUser 
                        ? "Usuário registrado com sucesso." 
                        : "Acesso ao tenant criado com sucesso.",
                    User = userInfo,
                    Token = token,
                    ExpiresAt = DateTime.UtcNow.AddHours(24)
                };
            }
            catch (Exception ex)
            {
                return new AuthResponseDto
                {
                    Success = false,
                    Message = $"Erro interno: {ex.Message}"
                };
            }
        }

        public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request)
        {
            try
            {
                var user = await _userManager.FindByEmailAsync(request.Email);

                if (user == null || !user.IsActive)
                {
                    return new AuthResponseDto
                    {
                        Success = false,
                        Message = "Email ou senha inválidos."
                    };
                }

                // Determinar qual UserTenant buscar
                UserTenant? userTenant;
                Tenant? tenant = null;

                if (string.IsNullOrEmpty(request.TenantIdentifier))
                {
                    // Login como Admin global (TenantId = null)
                    userTenant = await _context.UserTenants
                        .FirstOrDefaultAsync(ut => 
                            ut.ApplicationUserId == user.Id && 
                            ut.TenantId == null &&
                            ut.Role == UserRoles.Admin);
                }
                else
                {
                    tenant = await _tenantRepository.GetByTenantIdentifierAsync(request.TenantIdentifier);
                    if (tenant == null)
                    {
                        return new AuthResponseDto
                        {
                            Success = false,
                            Message = "Tenant não encontrado."
                        };
                    }

                    if (!tenant.Ativo)
                    {
                        return new AuthResponseDto
                        {
                            Success = false,
                            Message = "Tenant inativo."
                        };
                    }

                    var tenantId = tenant.Id;
                    userTenant = await _context.UserTenants
                        .FirstOrDefaultAsync(ut => 
                            ut.ApplicationUserId == user.Id && 
                            ut.TenantId == tenantId);
                }

                if (userTenant == null || !userTenant.IsActive)
                {
                    return new AuthResponseDto
                    {
                        Success = false,
                        Message = "Email ou senha inválidos."
                    };
                }

                // Verificar senha específica do tenant
                var verificationResult = _passwordHasher.VerifyHashedPassword(
                    user, 
                    userTenant.PasswordHash, 
                    request.Password);

                if (verificationResult == PasswordVerificationResult.Failed)
                {
                    return new AuthResponseDto
                    {
                        Success = false,
                        Message = "Email ou senha inválidos."
                    };
                }

                // Atualizar último login
                userTenant.LastLoginAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                // Buscar informações completas
                var userInfo = await GetUserInfoAsync(user.Identifier, tenant?.TenantIdentifier);

                // Gerar token JWT
                var token = GenerateJwtToken(user, userTenant, tenant);

                return new AuthResponseDto
                {
                    Success = true,
                    Message = "Login realizado com sucesso.",
                    User = userInfo,
                    Token = token,
                    ExpiresAt = DateTime.UtcNow.AddHours(24)
                };
            }
            catch (Exception ex)
            {
                return new AuthResponseDto
                {
                    Success = false,
                    Message = $"Erro interno: {ex.Message}"
                };
            }
        }

        public async Task<AuthResponseDto> GetCurrentUserAsync(Guid userId)
        {
            try
            {
                var user = await _userManager.Users
                    .FirstOrDefaultAsync(u => u.Identifier == userId);

                if (user == null || !user.IsActive)
                {
                    return new AuthResponseDto
                    {
                        Success = false,
                        Message = "Usuário não encontrado."
                    };
                }

                return new AuthResponseDto
                {
                    Success = true,
                    User = await GetUserInfoAsync(userId, null)
                };
            }
            catch (Exception ex)
            {
                return new AuthResponseDto
                {
                    Success = false,
                    Message = $"Erro interno: {ex.Message}"
                };
            }
        }

        public async Task<bool> ChangePasswordAsync(Guid userId, ChangePasswordRequestDto request)
        {
            // TODO: Implementar mudança de senha considerando multi-tenancy
            // Deve permitir mudar senha específica de um tenant
            throw new NotImplementedException("ChangePassword com multi-tenancy precisa de refatoração.");
        }

        public async Task<bool> ForgotPasswordAsync(ForgotPasswordRequestDto request)
        {
            // TODO: Implementar recuperação de senha considerando multi-tenancy
            throw new NotImplementedException("ForgotPassword com multi-tenancy precisa de refatoração.");
        }

        public async Task<bool> ResetPasswordAsync(ResetPasswordRequestDto request)
        {
            // TODO: Implementar reset de senha considerando multi-tenancy
            throw new NotImplementedException("ResetPassword com multi-tenancy precisa de refatoração.");
        }

        public Task LogoutAsync()
        {
            // Logout é gerenciado no lado do cliente (remover token JWT)
            return Task.CompletedTask;
        }

        private string GenerateJwtToken(ApplicationUser user, UserTenant userTenant, Tenant? tenant)
        {
            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Identifier.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email!),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.Role, userTenant.Role),
                new Claim("userTenantId", userTenant.Identifier.ToString())
            };

            // Adicionar claim de tenant se aplicável
            if (tenant != null)
            {
                claims.Add(new Claim("tenantId", tenant.TenantIdentifier));
                claims.Add(new Claim("tenantName", tenant.Nome));
            }

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["Jwt:Key"] ?? "default-secret-key-for-development-only"));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"] ?? "MarketMultiTenant",
                audience: _configuration["Jwt:Audience"] ?? "MarketMultiTenant",
                claims: claims,
                expires: DateTime.UtcNow.AddHours(24),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private async Task<UserInfoDto> GetUserInfoAsync(Guid userIdentifier, string? currentTenantIdentifier)
        {
            var user = await _userManager.Users
                .Include(u => u.UserTenants)
                .FirstOrDefaultAsync(u => u.Identifier == userIdentifier);

            if (user == null)
                throw new InvalidOperationException("Usuário não encontrado.");

            // Buscar todos os tenants do usuário
            var userTenantsInfo = new List<UserTenantInfoDto>();
            
            foreach (var ut in user.UserTenants.Where(ut => ut.IsActive))
            {
                if (ut.TenantId.HasValue)
                {
                    var tenant = await _tenantRepository.GetByIdAsync(ut.TenantId.Value);
                    if (tenant != null)
                    {
                        userTenantsInfo.Add(new UserTenantInfoDto
                        {
                            TenantIdentifier = tenant.TenantIdentifier,
                            TenantName = tenant.Nome,
                            Role = ut.Role,
                            IsActive = ut.IsActive && tenant.Ativo
                        });
                    }
                }
                else if (ut.Role == UserRoles.Admin)
                {
                    // Admin global
                    userTenantsInfo.Add(new UserTenantInfoDto
                    {
                        TenantIdentifier = string.Empty,
                        TenantName = "Administrador Global",
                        Role = UserRoles.Admin,
                        IsActive = ut.IsActive
                    });
                }
            }

            // Determinar contexto atual
            var currentUserTenant = user.UserTenants.FirstOrDefault(ut => 
            {
                if (string.IsNullOrEmpty(currentTenantIdentifier))
                {
                    return ut.TenantId == null && ut.Role == UserRoles.Admin;
                }
                else
                {
                    var tenant = _tenantRepository.GetByTenantIdentifierAsync(currentTenantIdentifier).Result;
                    return tenant != null && ut.TenantId == tenant.Id;
                }
            });

            return new UserInfoDto
            {
                Id = user.Id,
                Identifier = user.Identifier,
                Email = user.Email!,
                FirstName = user.FirstName ?? string.Empty,
                LastName = user.LastName ?? string.Empty,
                FullName = user.FullName,
                IsActive = user.IsActive,
                CreatedAt = user.DataCriacao,
                CurrentRole = currentUserTenant?.Role ?? UserRoles.Customer,
                CurrentTenantIdentifier = currentTenantIdentifier,
                Tenants = userTenantsInfo
            };
        }
    }
}
