using FluentValidation;
using CompanyRegistrationAPI.Models.DTOs;

namespace CompanyRegistrationAPI.Models.Validators
{
    /// <summary>
    /// Validator for login credentials
    /// </summary>
    public class LoginDtoValidator : AbstractValidator<LoginDto>
    {
        public LoginDtoValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email address is required")
                .EmailAddress().WithMessage("Invalid email address format")
                .MaximumLength(255).WithMessage("Email address cannot exceed 255 characters");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required")
                .MinimumLength(6).WithMessage("Password must be at least 6 characters long")
                .MaximumLength(255).WithMessage("Password cannot exceed 255 characters");
        }
    }
} 