using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CompanyRegistrationAPI.Data.Entities
{
    /// <summary>
    /// Company entity - contains basic company information
    /// </summary>
    public class Company
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Company Arabic name is required")]
        [StringLength(200, ErrorMessage = "Company Arabic name cannot exceed 200 characters")]
        public string ArabicName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Company English name is required")]
        [StringLength(200, ErrorMessage = "Company English name cannot exceed 200 characters")]
        public string EnglishName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email address is required")]
        [EmailAddress(ErrorMessage = "Invalid email address format")]
        [StringLength(255, ErrorMessage = "Email address cannot exceed 255 characters")]
        public string Email { get; set; } = string.Empty;

        [StringLength(20, ErrorMessage = "Phone number cannot exceed 20 characters")]
        public string? PhoneNumber { get; set; }

        [StringLength(500, ErrorMessage = "Website URL cannot exceed 500 characters")]
        public string? WebsiteUrl { get; set; }

        [StringLength(500, ErrorMessage = "Logo path cannot exceed 500 characters")]
        public string? LogoPath { get; set; }

        [Required]
        public bool IsEmailVerified { get; set; } = false;

        [Required]
        public bool IsActive { get; set; } = true;

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        // Navigation Properties
        public virtual User? User { get; set; }
        public virtual ICollection<OTP> OTPs { get; set; } = new List<OTP>();
        public virtual CompanyLogo? CompanyLogo { get; set; }
    }
} 