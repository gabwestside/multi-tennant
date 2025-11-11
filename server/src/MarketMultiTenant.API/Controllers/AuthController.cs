using MarketMultiTenant.API.Mappers;
using MarketMultiTenant.API.Models.Auth;
using MarketMultiTenant.API.Models.Base;
using MarketMultiTenant.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MarketMultiTenant.API.Controllers
{
    [Route("api/auth")]
    public class AuthController : BaseApiController
    {
        private readonly IAuthService _authService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IAuthService authService, ILogger<AuthController> logger)
        {
            _authService = authService;
            _logger = logger;
        }

        /// <summary>
        /// Registra um novo usuário ou adiciona acesso a um tenant existente
        /// </summary>
        /// <remarks>
        /// Para Admin Global: Não enviar tenantIdentifier, role = "Admin"
        /// Para roles de tenant: Enviar tenantIdentifier obrigatório, role = "AdminTenant", "Manager", "Employee" ou "Customer"
        /// 
        /// Se o email já existir, adiciona um novo acesso ao tenant especificado com senha independente.
        /// </remarks>
        [HttpPost("register")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(AuthResponse), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            try
            {
                _logger.LogInformation("Iniciando registro de usuário: {Email}, Role: {Role}, Tenant: {Tenant}", 
                    request.Email, request.Role ?? "Customer", request.TenantIdentifier ?? "Global");
                    
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var result = await _authService.RegisterAsync(request.ToDto());
                
                if (!result.Success)
                {
                    _logger.LogWarning("Falha no registro: {Email} - {Message}", request.Email, result.Message);
                    return BadRequest(new { error = result.Message });
                }
                
                _logger.LogInformation("Usuário registrado com sucesso: {Email}", request.Email);
                return Ok(result.ToApiResponse());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro interno ao registrar usuário: {Email}", request.Email);
                return BadRequest(new { error = "Ocorreu um erro interno." });
            }
        }

        /// <summary>
        /// Realiza login do usuário em contexto específico
        /// </summary>
        /// <remarks>
        /// Para Admin Global: Não enviar tenantIdentifier
        /// Para login em tenant: Enviar tenantIdentifier obrigatório
        /// 
        /// Cada tenant requer sua própria senha. O mesmo email pode ter senhas diferentes em tenants diferentes.
        /// </remarks>
        [HttpPost("login")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(AuthResponse), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            try
            {
                _logger.LogInformation("Tentativa de login: {Email}, Tenant: {Tenant}", 
                    request.Email, request.TenantIdentifier ?? "Global");
                    
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var result = await _authService.LoginAsync(request.ToDto());
                
                if (!result.Success)
                {
                    _logger.LogWarning("Falha no login: {Email} - {Message}", request.Email, result.Message);
                    return BadRequest(new { error = result.Message });
                }
                
                _logger.LogInformation("Login realizado com sucesso: {Email}", request.Email);
                return Ok(result.ToApiResponse());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro interno no login: {Email}", request.Email);
                return BadRequest(new { error = "Ocorreu um erro interno." });
            }
        }

        /// <summary>
        /// Obtém informações do usuário atual incluindo todos os tenants com acesso
        /// </summary>
        /// <remarks>
        /// Retorna informações do usuário, a role atual no contexto do token,
        /// e lista de todos os tenants aos quais o usuário tem acesso.
        /// </remarks>
        [HttpGet("me")]
        [Authorize]
        [ProducesResponseType(typeof(AuthResponse), 200)]
        [ProducesResponseType(401)]
        public async Task<IActionResult> GetCurrentUser()
        {
            try
            {
                var userIdClaim = User.FindFirst("sub") ?? User.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier");

                if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
                    return Unauthorized(new { error = "Token inválido" });

                _logger.LogInformation("Buscando informações do usuário atual: {UserId}", userId);
                var result = await _authService.GetCurrentUserAsync(userId);
                
                if (!result.Success)
                {
                    _logger.LogWarning("Falha ao obter informações do usuário: {UserId} - {Message}", userId, result.Message);
                    return BadRequest(new { error = result.Message });
                }
                
                _logger.LogInformation("Informações do usuário obtidas: {UserId}", userId);
                return Ok(result.ToApiResponse());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro interno ao obter usuário atual.");
                return BadRequest(new { error = "Ocorreu um erro interno." });
            }
        }

        /// <summary>
        /// Altera a senha do usuário atual
        /// </summary>
        [HttpPost("change-password")]
        [Authorize]
        [ProducesResponseType(typeof(MessageResponse), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var userIdClaim = User.FindFirst("sub") ?? User.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier");

                if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
                    return Unauthorized(new { error = "Token inválido" });

                _logger.LogInformation("Alterando senha do usuário: {UserId}", userId);

                var success = await _authService.ChangePasswordAsync(userId, request.ToDto());

                if (!success)
                    return BadRequest(new { error = "Falha ao alterar senha. Verifique a senha atual." });

                _logger.LogInformation("Senha alterada com sucesso: {UserId}", userId);
                return Ok(new MessageResponse { Message = "Senha alterada com sucesso" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro interno ao alterar senha.");
                return BadRequest(new { error = "Ocorreu um erro interno." });
            }
        }

        /// <summary>
        /// Solicita redefinição de senha
        /// </summary>
        [HttpPost("forgot-password")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(MessageResponse), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request)
        {
            try
            {
                _logger.LogInformation("Solicitação de redefinição de senha: {Email}", request.Email);
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var success = await _authService.ForgotPasswordAsync(request.ToDto());

                // Sempre retorna sucesso por segurança (não revela se o email existe)
                _logger.LogInformation("Solicitação de redefinição processada: {Email}", request.Email);
                return Ok(new MessageResponse { Message = "Se o email existir, você receberá instruções para redefinir sua senha." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro interno na solicitação de redefinição de senha: {Email}", request.Email);
                return BadRequest(new { error = "Ocorreu um erro interno." });
            }
        }

        /// <summary>
        /// Redefine a senha usando token
        /// </summary>
        [HttpPost("reset-password")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(MessageResponse), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
        {
            try
            {
                _logger.LogInformation("Redefinindo senha com token.");
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var success = await _authService.ResetPasswordAsync(request.ToDto());

                if (!success)
                    return BadRequest(new { error = "Token inválido ou expirado." });

                _logger.LogInformation("Senha redefinida com sucesso.");
                return Ok(new MessageResponse { Message = "Senha redefinida com sucesso." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro interno ao redefinir senha.");
                return BadRequest(new { error = "Ocorreu um erro interno." });
            }
        }

        /// <summary>
        /// Realiza logout do usuário
        /// </summary>
        [HttpPost("logout")]
        [Authorize]
        [ProducesResponseType(typeof(MessageResponse), 200)]
        public async Task<IActionResult> Logout()
        {
            try
            {
                _logger.LogInformation("Realizando logout.");
                await _authService.LogoutAsync();
                _logger.LogInformation("Logout realizado com sucesso.");
                return Ok(new MessageResponse { Message = "Logout realizado com sucesso" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro interno no logout.");
                return BadRequest(new { error = "Ocorreu um erro interno." });
            }
        }

        /// <summary>
        /// Lista todos os tenants aos quais o usuário tem acesso
        /// </summary>
        /// <remarks>
        /// Retorna a lista de tenants com as respectivas roles e status de cada acesso.
        /// Útil para implementar um seletor de tenant na interface.
        /// </remarks>
        [HttpGet("tenants")]
        [Authorize]
        [ProducesResponseType(typeof(UserTenantsResponse), 200)]
        [ProducesResponseType(401)]
        public async Task<IActionResult> GetUserTenants()
        {
            try
            {
                var userIdClaim = User.FindFirst("sub");
                if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
                    return Unauthorized(new { error = "Token inválido" });

                _logger.LogInformation("Listando tenants do usuário: {UserId}", userId);
                var result = await _authService.GetCurrentUserAsync(userId);
                
                if (!result.Success || result.User == null)
                    return BadRequest(new { error = "Não foi possível obter informações do usuário" });

                return Ok(new UserTenantsResponse
                {
                    Tenants = result.User.Tenants.Select(t => new UserTenantInfo
                    {
                        TenantIdentifier = t.TenantIdentifier,
                        TenantName = t.TenantName,
                        Role = t.Role,
                        IsActive = t.IsActive
                    }).ToList(),
                    CurrentTenant = result.User.CurrentTenantIdentifier,
                    CurrentRole = result.User.CurrentRole
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro interno ao listar tenants do usuário.");
                return BadRequest(new { error = "Ocorreu um erro interno." });
            }
        }

        /// <summary>
        /// Obtém informações do contexto atual (tenant e role)
        /// </summary>
        /// <remarks>
        /// Retorna o tenant e role do contexto atual baseado no token JWT.
        /// </remarks>
        [HttpGet("context")]
        [Authorize]
        [ProducesResponseType(typeof(CurrentContextResponse), 200)]
        [ProducesResponseType(401)]
        public IActionResult GetCurrentContext()
        {
            try
            {
                var userIdClaim = User.FindFirst("sub");
                var emailClaim = User.FindFirst("email") ?? User.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress");
                var roleClaim = User.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/role");
                var tenantIdClaim = User.FindFirst("tenantId");
                var tenantNameClaim = User.FindFirst("tenantName");

                if (userIdClaim == null)
                    return Unauthorized(new { error = "Token inválido" });

                return Ok(new CurrentContextResponse
                {
                    UserId = userIdClaim.Value,
                    Email = emailClaim?.Value,
                    Role = roleClaim?.Value,
                    TenantId = tenantIdClaim?.Value,
                    TenantName = tenantNameClaim?.Value,
                    IsGlobalAdmin = string.IsNullOrEmpty(tenantIdClaim?.Value) && roleClaim?.Value == "Admin"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro interno ao obter contexto atual.");
                return BadRequest(new { error = "Ocorreu um erro interno." });
            }
        }

        /// <summary>
        /// Valida se o token atual é válido
        /// </summary>
        [HttpGet("validate-token")]
        [Authorize]
        [ProducesResponseType(typeof(ValidateTokenResponse), 200)]
        [ProducesResponseType(401)]
        public IActionResult ValidateToken()
        {
            try
            {
                var userIdClaim = User.FindFirst("sub");
                if (userIdClaim == null)
                    return Unauthorized(new ValidateTokenResponse { Valid = false, Error = "Token inválido" });

                return Ok(new ValidateTokenResponse
                {
                    Valid = true,
                    ExpiresAt = User.FindFirst("exp")?.Value
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao validar token.");
                return Ok(new ValidateTokenResponse { Valid = false, Error = "Erro ao validar token" });
            }
        }
    }
}