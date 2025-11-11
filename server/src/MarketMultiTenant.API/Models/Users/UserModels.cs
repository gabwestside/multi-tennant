using System.ComponentModel.DataAnnotations;

namespace MarketMultiTenant.API.Models.Users
{
    public class UserResponse
    {
        public Guid Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<string> Roles { get; set; } = new();
        public string? TenantIdentifier { get; set; }
        public string? TenantName { get; set; }
    }

    public class CreateUserRequest
    {
        [Required(ErrorMessage = "Email é obrigatório")]
        [EmailAddress(ErrorMessage = "Email inválido")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Senha é obrigatória")]
        [MinLength(6, ErrorMessage = "Senha deve ter pelo menos 6 caracteres")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Nome é obrigatório")]
        [MinLength(2, ErrorMessage = "Nome deve ter pelo menos 2 caracteres")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Sobrenome é obrigatório")]
        [MinLength(2, ErrorMessage = "Sobrenome deve ter pelo menos 2 caracteres")]
        public string LastName { get; set; } = string.Empty;

        public List<string> Roles { get; set; } = new();
        public bool IsActive { get; set; } = true;
        public string? TenantIdentifier { get; set; }
    }

    public class UpdateUserRequest
    {
        [Required(ErrorMessage = "Email é obrigatório")]
        [EmailAddress(ErrorMessage = "Email inválido")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Nome é obrigatório")]
        [MinLength(2, ErrorMessage = "Nome deve ter pelo menos 2 caracteres")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Sobrenome é obrigatório")]
        [MinLength(2, ErrorMessage = "Sobrenome deve ter pelo menos 2 caracteres")]
        public string LastName { get; set; } = string.Empty;

        public List<string> Roles { get; set; } = new();
        public bool IsActive { get; set; }
        public string? TenantIdentifier { get; set; }
    }

    public class AssignRoleRequest
    {
        [Required(ErrorMessage = "UserId é obrigatório")]
        public Guid UserId { get; set; }

        [Required(ErrorMessage = "RoleName é obrigatório")]
        public string RoleName { get; set; } = string.Empty;
    }

    public class RemoveRoleRequest
    {
        [Required(ErrorMessage = "UserId é obrigatório")]
        public long UserId { get; set; }

        [Required(ErrorMessage = "RoleName é obrigatório")]
        public string RoleName { get; set; } = string.Empty;
    }

    public class CreateRoleRequest
    {
        [Required(ErrorMessage = "Nome da role é obrigatório")]
        [MinLength(2, ErrorMessage = "Nome da role deve ter pelo menos 2 caracteres")]
        public string RoleName { get; set; } = string.Empty;

        public string? Description { get; set; }
    }

    public class PagedUsersResponse
    {
        public IEnumerable<UserResponse> Data { get; set; } = new List<UserResponse>();
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
        public bool HasNextPage => PageNumber < TotalPages;
        public bool HasPreviousPage => PageNumber > 1;
    }
}