using AutoMapper;
using CompanyRegistrationAPI.Data.Entities;
using CompanyRegistrationAPI.Models.DTOs;

namespace CompanyRegistrationAPI.Configurations
{
    /// <summary>
    /// AutoMapper Profile for mapping between entities and DTOs
    /// </summary>
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            // Company mappings
            CreateMap<Company, CompanySignUpDto>()
                .ForMember(dest => dest.ArabicName, opt => opt.MapFrom(src => src.ArabicName))
                .ForMember(dest => dest.EnglishName, opt => opt.MapFrom(src => src.EnglishName))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
                .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.PhoneNumber))
                .ForMember(dest => dest.WebsiteUrl, opt => opt.MapFrom(src => src.WebsiteUrl));

            CreateMap<CompanySignUpDto, Company>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.LogoPath, opt => opt.Ignore())
                .ForMember(dest => dest.IsEmailVerified, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.User, opt => opt.Ignore())
                .ForMember(dest => dest.OTPs, opt => opt.Ignore())
                .ForMember(dest => dest.CompanyLogo, opt => opt.Ignore());

            // User mappings (if needed in the future)
            // CreateMap<User, UserDto>();
            // CreateMap<UserDto, User>();

            // Company Response mappings
            CreateMap<Company, CompanyResponseDto>();

            // Company Update mappings
            CreateMap<CompanyUpdateDto, Company>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Email, opt => opt.Ignore())
                .ForMember(dest => dest.LogoPath, opt => opt.Ignore())
                .ForMember(dest => dest.IsEmailVerified, opt => opt.Ignore())
                .ForMember(dest => dest.IsActive, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.User, opt => opt.Ignore())
                .ForMember(dest => dest.OTPs, opt => opt.Ignore())
                .ForMember(dest => dest.CompanyLogo, opt => opt.Ignore());

            // OTP mappings (if needed in the future)
            // CreateMap<OTP, OTPDto>();
            // CreateMap<OTPDto, OTP>();
        }
    }
} 