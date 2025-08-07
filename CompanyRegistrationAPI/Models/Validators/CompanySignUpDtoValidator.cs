using FluentValidation;
using CompanyRegistrationAPI.Models.DTOs;
using CompanyRegistrationAPI.Repository.Interfaces;

namespace CompanyRegistrationAPI.Models.Validators
{
    /// <summary>
    /// Validator for CompanySignUpDto
    /// </summary>
    public class CompanySignUpDtoValidator : AbstractValidator<CompanySignUpDto>
    {
        private readonly ICompanyRepository _companyRepository;

        public CompanySignUpDtoValidator(ICompanyRepository companyRepository)
        {
            _companyRepository = companyRepository;

            RuleFor(x => x.ArabicName)
                .NotEmpty().WithMessage("Company Arabic name is required")
                .MaximumLength(200).WithMessage("Company Arabic name cannot exceed 200 characters")
                .Matches(@"^[\u0600-\u06FF\s]+$").WithMessage("Company Arabic name must contain only Arabic characters");

            RuleFor(x => x.EnglishName)
                .NotEmpty().WithMessage("Company English name is required")
                .MaximumLength(200).WithMessage("Company English name cannot exceed 200 characters")
                .Matches(@"^[a-zA-Z\s]+$").WithMessage("Company English name must contain only English characters");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email address is required")
                .EmailAddress().WithMessage("Invalid email address format")
                .MaximumLength(255).WithMessage("Email address cannot exceed 255 characters");

            RuleFor(x => x.PhoneNumber)
                .MaximumLength(20).WithMessage("Phone number cannot exceed 20 characters")
                .Matches(@"^[\+]?[0-9\s\-\(\)]+$").When(x => !string.IsNullOrEmpty(x.PhoneNumber))
                .WithMessage("Invalid phone number format");

            RuleFor(x => x.WebsiteUrl)
                .MaximumLength(500).WithMessage("Website URL cannot exceed 500 characters")
                .Must(BeAValidUrl).When(x => !string.IsNullOrEmpty(x.WebsiteUrl))
                .WithMessage("Invalid website URL format");

            RuleFor(x => x.LogoUrl)
                .MaximumLength(500).WithMessage("Logo URL cannot exceed 500 characters")
                .Must(BeAValidUrl).When(x => !string.IsNullOrEmpty(x.LogoUrl))
                .WithMessage("Invalid logo URL format");
        }

        private static bool BeAValidUrl(string? url)
        {
            if (string.IsNullOrEmpty(url))
                return true;

            return Uri.TryCreate(url, UriKind.Absolute, out _);
        }
    }
} 