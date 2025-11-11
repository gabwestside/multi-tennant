using MarketMultiTenant.API.Models.Auth;
using MarketMultiTenant.Application.DTOs.Auth;

namespace MarketMultiTenant.API.Mappers
{
    public static class AuthMapper
    {
        public static RegisterRequestDto ToDto(this RegisterRequest request)
        {
            return new RegisterRequestDto
            {
                Email = request.Email,
                Password = request.Password,
                ConfirmPassword = request.ConfirmPassword,
                FirstName = request.FirstName,
                LastName = request.LastName,
                TenantIdentifier = request.TenantIdentifier,
                Role = request.Role
            };
        }

        public static LoginRequestDto ToDto(this LoginRequest request)
        {
            return new LoginRequestDto
            {
                Email = request.Email,
                Password = request.Password,
                RememberMe = request.RememberMe,
                TenantIdentifier = request.TenantIdentifier
            };
        }

        public static ChangePasswordRequestDto ToDto(this ChangePasswordRequest request)
        {
            return new ChangePasswordRequestDto
            {
                CurrentPassword = request.CurrentPassword,
                NewPassword = request.NewPassword,
                ConfirmNewPassword = request.ConfirmNewPassword
            };
        }

        public static ForgotPasswordRequestDto ToDto(this ForgotPasswordRequest request)
        {
            return new ForgotPasswordRequestDto
            {
                Email = request.Email
            };
        }

        public static ResetPasswordRequestDto ToDto(this ResetPasswordRequest request)
        {
            return new ResetPasswordRequestDto
            {
                Email = request.Email,
                Token = request.Token,
                NewPassword = request.NewPassword,
                ConfirmNewPassword = request.ConfirmNewPassword
            };
        }

        public static AuthResponse ToApiResponse(this AuthResponseDto dto)
        {
            return new AuthResponse
            {
                Success = dto.Success,
                Message = dto.Message,
                User = dto.User != null ? new UserInfo
                {
                    Id = dto.User.Identifier,
                    Email = dto.User.Email,
                    FirstName = dto.User.FirstName,
                    LastName = dto.User.LastName,
                    TenantIdentifier = dto.User.CurrentTenantIdentifier,
                    CreatedAt = dto.User.CreatedAt
                } : null,
                Token = dto.Token,
                ExpiresAt = dto.ExpiresAt
            };
        }
    }
}