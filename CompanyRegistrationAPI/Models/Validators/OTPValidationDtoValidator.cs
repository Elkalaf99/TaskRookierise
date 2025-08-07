using FluentValidation;
using CompanyRegistrationAPI.Models.DTOs;

namespace CompanyRegistrationAPI.Models.Validators
{
    /// <summary>
    /// Validator for OTP validation
    /// </summary>
    public class OTPValidationDtoValidator : AbstractValidator<OTPValidationDto>
    {
        public OTPValidationDtoValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email address is required")
                .EmailAddress().WithMessage("Invalid email address format")
                .MaximumLength(255).WithMessage("Email address cannot exceed 255 characters");

            RuleFor(x => x.OTPCode)
                .NotEmpty().WithMessage("OTP code is required")
                .MaximumLength(10).WithMessage("OTP code cannot exceed 10 characters")
                .Matches(@"^[0-9]+$").WithMessage("OTP code must contain only numbers");
        }
    }
} 