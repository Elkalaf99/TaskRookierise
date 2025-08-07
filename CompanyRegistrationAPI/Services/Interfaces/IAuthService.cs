using CompanyRegistrationAPI.Models.DTOs;

namespace CompanyRegistrationAPI.Services.Interfaces
{
    /// <summary>
    /// Interface for Auth Service
    /// </summary>
    public interface IAuthService
    {
        Task<ApiResponse<TokenResponseDto>> LoginAsync(LoginDto loginDto);
        Task<ApiResponse<bool>> LogoutAsync(string token);
        Task<ApiResponse<bool>> ValidateOTPAsync(OTPValidationDto otpDto);
        Task<ApiResponse<bool>> SetPasswordAsync(SetPasswordDto setPasswordDto);
        Task<ApiResponse<bool>> SendOTPAsync(string email);
    }
} 