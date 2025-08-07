using FluentValidation;
using CompanyRegistrationAPI.Models.DTOs;

namespace CompanyRegistrationAPI.Models.Validators
{
    /// <summary>
    /// Validator for company update
    /// </summary>
    public class CompanyUpdateDtoValidator : AbstractValidator<CompanyUpdateDto>
    {
        public CompanyUpdateDtoValidator()
        {
            RuleFor(x => x.ArabicName)
                .MaximumLength(200).WithMessage("Company Arabic name cannot exceed 200 characters")
                .When(x => !string.IsNullOrEmpty(x.ArabicName));

            RuleFor(x => x.EnglishName)
                .MaximumLength(200).WithMessage("Company English name cannot exceed 200 characters")
                .When(x => !string.IsNullOrEmpty(x.EnglishName));

            RuleFor(x => x.PhoneNumber)
                .Matches(@"^\+?[1-9]\d{1,14}$").WithMessage("Invalid phone number format")
                .When(x => !string.IsNullOrEmpty(x.PhoneNumber));

            RuleFor(x => x.WebsiteUrl)
                .Must(BeAValidUrl).WithMessage("Invalid website URL format")
                .When(x => !string.IsNullOrEmpty(x.WebsiteUrl));

            RuleFor(x => x.LogoUrl)
                .MaximumLength(500).WithMessage("Logo URL cannot exceed 500 characters")
                .Must(BeAValidUrl).WithMessage("Invalid logo URL format")
                .When(x => !string.IsNullOrEmpty(x.LogoUrl));
        }

        private bool BeAValidUrl(string? url)
        {
            if (string.IsNullOrEmpty(url))
                return true;

            return Uri.TryCreate(url, UriKind.Absolute, out var uriResult)
                && (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps);
        }
    }
} 