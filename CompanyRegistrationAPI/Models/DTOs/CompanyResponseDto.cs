namespace CompanyRegistrationAPI.Models.DTOs
{
    /// <summary>
    /// DTO for company response
    /// </summary>
    public class CompanyResponseDto
    {
        /// <summary>
        /// Company ID
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Company Arabic name
        /// </summary>
        public string ArabicName { get; set; } = string.Empty;

        /// <summary>
        /// Company English name
        /// </summary>
        public string EnglishName { get; set; } = string.Empty;

        /// <summary>
        /// Email address
        /// </summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Phone number
        /// </summary>
        public string? PhoneNumber { get; set; }

        /// <summary>
        /// Website URL
        /// </summary>
        public string? WebsiteUrl { get; set; }

        /// <summary>
        /// Logo URL
        /// </summary>
        public string? LogoUrl { get; set; }

        /// <summary>
        /// Email verification status
        /// </summary>
        public bool IsEmailVerified { get; set; }

        /// <summary>
        /// Company status
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Creation date
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Last update date
        /// </summary>
        public DateTime? UpdatedAt { get; set; }
    }
} 