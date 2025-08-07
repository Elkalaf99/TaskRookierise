namespace CompanyRegistrationAPI.Services.Interfaces
{
    /// <summary>
    /// Interface for Email Service
    /// </summary>
    public interface IEmailService
    {
        Task<bool> SendOTPEmailAsync(string email, string otpCode, string companyName);
        Task<bool> SendWelcomeEmailAsync(string email, string companyName);
    }
} 