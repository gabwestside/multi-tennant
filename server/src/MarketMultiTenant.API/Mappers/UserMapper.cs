using MarketMultiTenant.API.Models.Users;
using MarketMultiTenant.Application.DTOs.Auth;

namespace MarketMultiTenant.API.Mappers
{
    public static class UserMapper
    {
        public static UserResponse ToApiResponse(this UserListDto dto)
        {
            return new UserResponse
            {
                Id = dto.Identifier,
                Email = dto.Email,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                FullName = dto.FullName,
                IsActive = dto.IsActive,
                CreatedAt = dto.CreatedAt,
                Roles = dto.Roles,
                TenantIdentifier = dto.TenantIdentifier,
                TenantName = dto.TenantName
            };
        }

        public static IEnumerable<UserResponse> ToApiResponse(this IEnumerable<UserListDto> dtos)
        {
            return dtos.Select(dto => dto.ToApiResponse());
        }

        public static PagedUsersResponse ToApiResponse(this (IEnumerable<UserListDto> Items, int TotalCount) pagedResult, int pageNumber, int pageSize)
        {
            return new PagedUsersResponse
            {
                Data = pagedResult.Items.ToApiResponse(),
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = pagedResult.TotalCount
            };
        }

        public static CreateUserRequestDto ToDto(this CreateUserRequest request)
        {
            return new CreateUserRequestDto
            {
                Email = request.Email,
                Password = request.Password,
                FirstName = request.FirstName,
                LastName = request.LastName,
                Roles = request.Roles,
                IsActive = request.IsActive,
                TenantIdentifier = request.TenantIdentifier
            };
        }

        public static UpdateUserRequestDto ToDto(this UpdateUserRequest request)
        {
            return new UpdateUserRequestDto
            {
                Email = request.Email,
                FirstName = request.FirstName,
                LastName = request.LastName,
                Roles = request.Roles,
                IsActive = request.IsActive,
                TenantIdentifier = request.TenantIdentifier
            };
        }

        public static AssignRoleRequestDto ToDto(this AssignRoleRequest request)
        {
            return new AssignRoleRequestDto
            {
                UserId = request.UserId,
                RoleName = request.RoleName
            };
        }

        public static RemoveRoleRequestDto ToDto(this RemoveRoleRequest request)
        {
            return new RemoveRoleRequestDto
            {
                UserId = request.UserId,
                RoleName = request.RoleName
            };
        }
    }
}