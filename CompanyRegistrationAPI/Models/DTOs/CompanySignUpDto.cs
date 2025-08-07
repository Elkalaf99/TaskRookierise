using System.ComponentModel.DataAnnotations;

namespace CompanyRegistrationAPI.Models.DTOs
{
    /// <summary>
    /// DTO for registering a new company
    /// </summary>
    public class CompanySignUpDto
    {
        [Required(ErrorMessage = "Arabic company name is required")]
        [StringLength(200, ErrorMessage = "Arabic company name cannot exceed 200 characters")]
        public string ArabicName { get; set; } = string.Empty;

        [Required(ErrorMessage = "English company name is required")]
        [StringLength(200, ErrorMessage = "English company name cannot exceed 200 characters")]
        public string EnglishName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [StringLength(255, ErrorMessage = "Email cannot exceed 255 characters")]
        public string Email { get; set; } = string.Empty;

        [StringLength(20, ErrorMessage = "Phone number cannot exceed 20 characters")]
        public string? PhoneNumber { get; set; }

        [StringLength(500, ErrorMessage = "Website URL cannot exceed 500 characters")]
        public string? WebsiteUrl { get; set; }

        [StringLength(500, ErrorMessage = "Logo URL cannot exceed 500 characters")]
        public string? LogoUrl { get; set; }
    }
} 