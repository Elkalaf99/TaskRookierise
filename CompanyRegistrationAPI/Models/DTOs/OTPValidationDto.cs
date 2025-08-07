using System.ComponentModel.DataAnnotations;

namespace CompanyRegistrationAPI.Models.DTOs
{
    /// <summary>
    /// DTO for OTP validation
    /// </summary>
    public class OTPValidationDto
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "OTP code is required")]
        [StringLength(10, ErrorMessage = "OTP code cannot exceed 10 characters")]
        public string OTPCode { get; set; } = string.Empty;
    }
} 