using MarketMultiTenant.Application.DTOs.Auth;

namespace MarketMultiTenant.Application.Services
{
    public interface IUserManagementService
    {
        Task<IEnumerable<UserListDto>> GetAllUsersAsync(string tenantId = null);
        Task<(IEnumerable<UserListDto> Items, int TotalCount)> GetPagedAsync(int pageNumber, int pageSize, string tenantId = null);
        Task<UserListDto?> GetUserByIdAsync(long userId);
        Task<UserListDto?> GetUserByIdentifierAsync(Guid userId, string tenantId = null);
        Task<IEnumerable<UserListDto>> GetUsersByTenantAsync(string tenantIdentifier);
        Task<UserListDto?> CreateUserAsync(CreateUserRequestDto request, string tenantId = null);
        Task<UserListDto?> UpdateUserAsync(Guid userId, UpdateUserRequestDto request, string tenantId = null);
        Task<bool> DeleteUserAsync(Guid userId, string tenantId = null);
        Task<bool> ActivateUserAsync(Guid userId, string tenantId = null);
        Task<bool> DeactivateUserAsync(Guid userId, string tenantId = null);
        Task<bool> AssignRoleToUserAsync(AssignRoleRequestDto request, string tenantId = null);
        Task<bool> RemoveRoleFromUserAsync(RemoveRoleRequestDto request, string tenantId = null);
        Task<IEnumerable<string>> GetAllRolesAsync(string tenantId = null);
        Task<bool> CreateRoleAsync(string roleName, string? description = null, string tenantId = null);
    }
}