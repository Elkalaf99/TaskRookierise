namespace CompanyRegistrationAPI.Models.DTOs
{
    /// <summary>
    /// DTO for updating company information
    /// </summary>
    public class CompanyUpdateDto
    {
        /// <summary>
        /// Company Arabic name
        /// </summary>
        public string? ArabicName { get; set; }

        /// <summary>
        /// Company English name
        /// </summary>
        public string? EnglishName { get; set; }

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
    }
} 