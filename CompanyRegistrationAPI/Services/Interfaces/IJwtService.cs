using CompanyRegistrationAPI.Data.Entities;

namespace CompanyRegistrationAPI.Services.Interfaces
{
    /// <summary>
    /// Interface for JWT Service
    /// </summary>
    public interface IJwtService
    {
        /// <summary>
        /// Generate JWT token for user
        /// </summary>
        /// <param name="user">User entity</param>
        /// <param name="company">Company entity</param>
        /// <returns>JWT token string</returns>
        string GenerateToken(User user, Company company);

        /// <summary>
        /// Validate JWT token
        /// </summary>
        /// <param name="token">JWT token string</param>
        /// <returns>True if valid, false otherwise</returns>
        bool ValidateToken(string token);

        /// <summary>
        /// Validate JWT token with detailed result
        /// </summary>
        /// <param name="token">JWT token string</param>
        /// <returns>Token validation result</returns>
        (bool IsValid, string? ErrorMessage) ValidateTokenWithDetails(string token);

        /// <summary>
        /// Get user ID from JWT token
        /// </summary>
        /// <param name="token">JWT token string</param>
        /// <returns>User ID if valid, null otherwise</returns>
        int? GetUserIdFromToken(string token);

        /// <summary>
        /// Get company ID from JWT token
        /// </summary>
        /// <param name="token">JWT token string</param>
        /// <returns>Company ID if valid, null otherwise</returns>
        int? GetCompanyIdFromToken(string token);

        /// <summary>
        /// Get email from JWT token
        /// </summary>
        /// <param name="token">JWT token string</param>
        /// <returns>Email if valid, null otherwise</returns>
        string? GetEmailFromToken(string token);
    }
} 