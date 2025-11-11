namespace MarketMultiTenant.Application.DTOs.Auth
{
    public class CreateUserRequestDto
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public List<string> Roles { get; set; } = new();
        public bool IsActive { get; set; } = true;
        public string? TenantIdentifier { get; set; }
    }

    public class UpdateUserRequestDto
    {
        public string Email { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public List<string> Roles { get; set; } = new();
        public bool IsActive { get; set; }
        public string? TenantIdentifier { get; set; }
    }

    public class UserListDto
    {
        public long Id { get; set; }
        public Guid Identifier { get; set; }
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

    public class AssignRoleRequestDto
    {
        public Guid UserId { get; set; }
        public string RoleName { get; set; } = string.Empty;
    }

    public class RemoveRoleRequestDto
    {
        public long UserId { get; set; }
        public string RoleName { get; set; } = string.Empty;
    }
}