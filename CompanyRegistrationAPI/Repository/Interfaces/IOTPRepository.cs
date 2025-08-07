using CompanyRegistrationAPI.Data.Entities;

namespace CompanyRegistrationAPI.Repository.Interfaces
{
    /// <summary>
    /// Interface for OTP Repository
    /// </summary>
    public interface IOTPRepository
    {
        Task<OTP?> GetByIdAsync(int id);
        Task<OTP?> GetByEmailAndCodeAsync(string email, string otpCode);
        Task<OTP?> GetLatestByEmailAsync(string email);
        Task<OTP?> GetLatestValidOTPAsync(int companyId);
        Task<OTP> CreateAsync(OTP otp);
        Task<OTP> UpdateAsync(OTP otp);
        Task<bool> DeleteAsync(int id);
        Task<bool> DeleteExpiredOTPsAsync();
        Task<bool> IsOTPValidAsync(string email, string otpCode);
    }
} 