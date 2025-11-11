namespace MarketMultiTenant.Application.DTOs.Auth
{
    public class RegisterRequestDto
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string ConfirmPassword { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        
        /// <summary>
        /// Identificador do tenant. Obrigatório para roles específicas de tenant.
        /// Não deve ser informado para Admin global.
        /// </summary>
        public string? TenantIdentifier { get; set; }
        
        /// <summary>
        /// Role do usuário. Se não informado, será Customer por padrão.
        /// Para Admin, deixe TenantIdentifier vazio.
        /// </summary>
        public string? Role { get; set; }
    }

    public class LoginRequestDto
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public bool RememberMe { get; set; }
        
        /// <summary>
        /// Identificador do tenant para login específico.
        /// Deixe vazio para login como Admin global.
        /// </summary>
        public string? TenantIdentifier { get; set; }
    }

    public class AuthResponseDto
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public UserInfoDto? User { get; set; }
        public string? Token { get; set; }
        public DateTime? ExpiresAt { get; set; }
    }

    public class UserInfoDto
    {
        public long Id { get; set; }
        public Guid Identifier { get; set; }
        public string Email { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        
        /// <summary>
        /// Role específica no contexto do tenant atual (ou Admin se for global)
        /// </summary>
        public string CurrentRole { get; set; } = string.Empty;
        
        /// <summary>
        /// Identificador do tenant no contexto atual (null para Admin global)
        /// </summary>
        public string? CurrentTenantIdentifier { get; set; }
        
        /// <summary>
        /// Lista de todos os tenants aos quais o usuário tem acesso
        /// </summary>
        public List<UserTenantInfoDto> Tenants { get; set; } = new();
    }
    
    public class UserTenantInfoDto
    {
        public string TenantIdentifier { get; set; } = string.Empty;
        public string TenantName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }

    public class ChangePasswordRequestDto
    {
        public string CurrentPassword { get; set; } = string.Empty;
        public string NewPassword { get; set; } = string.Empty;
        public string ConfirmNewPassword { get; set; } = string.Empty;
    }

    public class ResetPasswordRequestDto
    {
        public string Email { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
        public string NewPassword { get; set; } = string.Empty;
        public string ConfirmNewPassword { get; set; } = string.Empty;
    }

    public class ForgotPasswordRequestDto
    {
        public string Email { get; set; } = string.Empty;
    }
}