using System.ComponentModel.DataAnnotations;

namespace MarketMultiTenant.API.Models.Auth
{
    public class RegisterRequest
    {
        [Required(ErrorMessage = "Email é obrigatório")]
        [EmailAddress(ErrorMessage = "Email inválido")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Senha é obrigatória")]
        [MinLength(6, ErrorMessage = "Senha deve ter pelo menos 6 caracteres")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Confirmação de senha é obrigatória")]
        [Compare("Password", ErrorMessage = "Senhas não coincidem")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Nome é obrigatório")]
        [MinLength(2, ErrorMessage = "Nome deve ter pelo menos 2 caracteres")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Sobrenome é obrigatório")]
        [MinLength(2, ErrorMessage = "Sobrenome deve ter pelo menos 2 caracteres")]
        public string LastName { get; set; } = string.Empty;

        /// <summary>
        /// Identificador do tenant. Obrigatório para roles de tenant.
        /// Deixe vazio para criar Admin global.
        /// </summary>
        public string? TenantIdentifier { get; set; }
        
        /// <summary>
        /// Role do usuário. Se não informado, será Customer por padrão.
        /// </summary>
        public string? Role { get; set; }
    }

    public class LoginRequest
    {
        [Required(ErrorMessage = "Email é obrigatório")]
        [EmailAddress(ErrorMessage = "Email inválido")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Senha é obrigatória")]
        public string Password { get; set; } = string.Empty;

        public bool RememberMe { get; set; }
        
        /// <summary>
        /// Identificador do tenant. Deixe vazio para login como Admin global.
        /// </summary>
        public string? TenantIdentifier { get; set; }
    }

    public class ChangePasswordRequest
    {
        [Required(ErrorMessage = "Senha atual � obrigat�ria")]
        public string CurrentPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Nova senha � obrigat�ria")]
        [MinLength(6, ErrorMessage = "Nova senha deve ter pelo menos 6 caracteres")]
        public string NewPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Confirma��o da nova senha � obrigat�ria")]
        [Compare("NewPassword", ErrorMessage = "Senhas n�o coincidem")]
        public string ConfirmNewPassword { get; set; } = string.Empty;
    }

    public class ForgotPasswordRequest
    {
        [Required(ErrorMessage = "Email � obrigat�rio")]
        [EmailAddress(ErrorMessage = "Email inv�lido")]
        public string Email { get; set; } = string.Empty;
    }

    public class ResetPasswordRequest
    {
        [Required(ErrorMessage = "Email � obrigat�rio")]
        [EmailAddress(ErrorMessage = "Email inv�lido")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Token � obrigat�rio")]
        public string Token { get; set; } = string.Empty;

        [Required(ErrorMessage = "Nova senha � obrigat�ria")]
        [MinLength(6, ErrorMessage = "Nova senha deve ter pelo menos 6 caracteres")]
        public string NewPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Confirma��o da nova senha � obrigat�ria")]
        [Compare("NewPassword", ErrorMessage = "Senhas n�o coincidem")]
        public string ConfirmNewPassword { get; set; } = string.Empty;
    }

    public class AuthResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public UserInfo? User { get; set; }
        public string? Token { get; set; }
        public DateTime? ExpiresAt { get; set; }
    }

    public class UserInfo
    {
        public Guid Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string FullName => $"{FirstName} {LastName}";
        public string? TenantIdentifier { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class UserTenantInfo
    {
        public string TenantIdentifier { get; set; } = string.Empty;
        public string TenantName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }

    public class UserTenantsResponse
    {
        public List<UserTenantInfo> Tenants { get; set; } = new();
        public string? CurrentTenant { get; set; }
        public string? CurrentRole { get; set; }
    }

    public class CurrentContextResponse
    {
        public string UserId { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? Role { get; set; }
        public string? TenantId { get; set; }
        public string? TenantName { get; set; }
        public bool IsGlobalAdmin { get; set; }
    }

    public class ValidateTokenResponse
    {
        public bool Valid { get; set; }
        public string? ExpiresAt { get; set; }
        public string? Error { get; set; }
    }
}