using FluentValidation;
using CompanyRegistrationAPI.Models.DTOs;

namespace CompanyRegistrationAPI.Models.Validators
{
    /// <summary>
    /// Validator for setting password
    /// </summary>
    public class SetPasswordDtoValidator : AbstractValidator<SetPasswordDto>
    {
        public SetPasswordDtoValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email address is required")
                .EmailAddress().WithMessage("Invalid email address format");

            RuleFor(x => x.OTPCode)
                .NotEmpty().WithMessage("OTP code is required")
                .MaximumLength(10).WithMessage("OTP code cannot exceed 10 characters")
                .Matches(@"^[0-9]+$").WithMessage("OTP code must contain only numbers");

            RuleFor(x => x.NewPassword)
                .NotEmpty().WithMessage("New password is required")
                .MinimumLength(6).WithMessage("Password must be at least 6 characters long")
                .MaximumLength(255).WithMessage("Password cannot exceed 255 characters")
                .Matches(@"^(?=.*[a-z])").WithMessage("Password must contain at least one lowercase letter")
                .Matches(@"^(?=.*[A-Z])").WithMessage("Password must contain at least one uppercase letter")
                .Matches(@"^(?=.*\d)").WithMessage("Password must contain at least one digit")
                .Matches(@"^(?=.*[^\da-zA-Z])").WithMessage("Password must contain at least one special character");

            RuleFor(x => x.ConfirmPassword)
                .NotEmpty().WithMessage("Password confirmation is required")
                .Equal(x => x.NewPassword).WithMessage("Password and confirmation do not match");
        }
    }
} 