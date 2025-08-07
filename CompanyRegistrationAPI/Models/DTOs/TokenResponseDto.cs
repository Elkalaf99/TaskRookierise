namespace CompanyRegistrationAPI.Models.DTOs
{
    /// <summary>
    /// DTO for JWT token response
    /// </summary>
    public class TokenResponseDto
    {
        /// <summary>
        /// JWT token
        /// </summary>
        public string Token { get; set; } = string.Empty;

        /// <summary>
        /// Token expiration time in minutes
        /// </summary>
        public int ExpiresInMinutes { get; set; }

        /// <summary>
        /// User ID
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// Company ID
        /// </summary>
        public int CompanyId { get; set; }

        /// <summary>
        /// User email
        /// </summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Company English name
        /// </summary>
        public string CompanyName { get; set; } = string.Empty;

        /// <summary>
        /// Company Arabic name
        /// </summary>
        public string CompanyArabicName { get; set; } = string.Empty;

        /// <summary>
        /// Token type (always "Bearer")
        /// </summary>
        public string TokenType { get; set; } = "Bearer";
    }
} 