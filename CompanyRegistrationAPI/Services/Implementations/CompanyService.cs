using AutoMapper;
using CompanyRegistrationAPI.Data.Entities;
using CompanyRegistrationAPI.Models.DTOs;
using CompanyRegistrationAPI.Repository.Interfaces;
using CompanyRegistrationAPI.Services.Interfaces;

namespace CompanyRegistrationAPI.Services.Implementations
{
    /// <summary>
    /// Implementation of Company Service
    /// </summary>
    public class CompanyService : ICompanyService
    {
        private readonly ICompanyRepository _companyRepository;
        private readonly IAuthService _authService;
        private readonly IFileService _fileService;
        private readonly IMapper _mapper;

        public CompanyService(ICompanyRepository companyRepository, IAuthService authService, IFileService fileService, IMapper mapper)
        {
            _companyRepository = companyRepository;
            _authService = authService;
            _fileService = fileService;
            _mapper = mapper;
        }

        public async Task<ApiResponse<CompanySignUpDto>> SignUpAsync(CompanySignUpDto signUpDto)
        {
            try
            {
                // Check if email already exists
                if (await _companyRepository.EmailExistsAsync(signUpDto.Email))
                {
                    return ApiResponse<CompanySignUpDto>.ErrorResult("Email address is already in use");
                }

                // Create company entity
                var company = new Company
                {
                    ArabicName = signUpDto.ArabicName,
                    EnglishName = signUpDto.EnglishName,
                    Email = signUpDto.Email,
                    PhoneNumber = signUpDto.PhoneNumber,
                    WebsiteUrl = signUpDto.WebsiteUrl,
                    LogoPath = signUpDto.LogoUrl, // Save LogoUrl in LogoPath
                    IsEmailVerified = false,
                    CreatedAt = DateTime.UtcNow
                };

                // Save company to database
                var createdCompany = await _companyRepository.CreateAsync(company);

                // Send OTP to email
                await _authService.SendOTPAsync(signUpDto.Email);

                // Return data with LogoUrl
                var resultDto = new CompanySignUpDto
                {
                    ArabicName = createdCompany.ArabicName,
                    EnglishName = createdCompany.EnglishName,
                    Email = createdCompany.Email,
                    PhoneNumber = createdCompany.PhoneNumber,
                    WebsiteUrl = createdCompany.WebsiteUrl,
                    LogoUrl = createdCompany.LogoPath // Return LogoUrl
                };

                return ApiResponse<CompanySignUpDto>.SuccessResult(resultDto, "Company registered successfully. Please check your email for verification code.");
            }
            catch (Exception ex)
            {
                return ApiResponse<CompanySignUpDto>.ErrorResult($"Error occurred while registering company: {ex.Message}");
            }
        }

        public async Task<ApiResponse<CompanyResponseDto>> GetCompanyByEmailAsync(string email)
        {
            try
            {
                var company = await _companyRepository.GetByEmailAsync(email);
                if (company == null)
                {
                    return ApiResponse<CompanyResponseDto>.ErrorResult("Company not found");
                }

                var companyDto = _mapper.Map<CompanyResponseDto>(company);
                
                // Get logo URL - first from LogoPath, then from FileService if not available
                if (!string.IsNullOrEmpty(company.LogoPath))
                {
                    companyDto.LogoUrl = company.LogoPath;
                }
                else
                {
                    var logoUrl = await _fileService.GetLogoUrlAsync(company.Id);
                    companyDto.LogoUrl = logoUrl;
                }

                return ApiResponse<CompanyResponseDto>.SuccessResult(companyDto);
            }
            catch (Exception ex)
            {
                return ApiResponse<CompanyResponseDto>.ErrorResult($"Error occurred while retrieving company data: {ex.Message}");
            }
        }

        public async Task<ApiResponse<CompanyResponseDto>> GetCompanyByIdAsync(int id)
        {
            try
            {
                var company = await _companyRepository.GetByIdAsync(id);
                if (company == null)
                {
                    return ApiResponse<CompanyResponseDto>.ErrorResult("Company not found");
                }

                var companyDto = _mapper.Map<CompanyResponseDto>(company);
                
                // Get logo URL - first from LogoPath, then from FileService if not available
                if (!string.IsNullOrEmpty(company.LogoPath))
                {
                    companyDto.LogoUrl = company.LogoPath;
                }
                else
                {
                    var logoUrl = await _fileService.GetLogoUrlAsync(company.Id);
                    companyDto.LogoUrl = logoUrl;
                }

                return ApiResponse<CompanyResponseDto>.SuccessResult(companyDto);
            }
            catch (Exception ex)
            {
                return ApiResponse<CompanyResponseDto>.ErrorResult($"Error occurred while retrieving company data: {ex.Message}");
            }
        }

        public async Task<ApiResponse<CompanyResponseDto>> UpdateCompanyAsync(int companyId, CompanyUpdateDto updateDto)
        {
            try
            {
                var company = await _companyRepository.GetByIdAsync(companyId);
                if (company == null)
                {
                    return ApiResponse<CompanyResponseDto>.ErrorResult("Company not found");
                }

                // Update properties if provided
                if (!string.IsNullOrEmpty(updateDto.ArabicName))
                    company.ArabicName = updateDto.ArabicName;
                
                if (!string.IsNullOrEmpty(updateDto.EnglishName))
                    company.EnglishName = updateDto.EnglishName;
                
                if (!string.IsNullOrEmpty(updateDto.PhoneNumber))
                    company.PhoneNumber = updateDto.PhoneNumber;
                
                if (!string.IsNullOrEmpty(updateDto.WebsiteUrl))
                    company.WebsiteUrl = updateDto.WebsiteUrl;

                if (!string.IsNullOrEmpty(updateDto.LogoUrl))
                    company.LogoPath = updateDto.LogoUrl;

                company.UpdatedAt = DateTime.UtcNow;

                var updatedCompany = await _companyRepository.UpdateAsync(company);
                var companyDto = _mapper.Map<CompanyResponseDto>(updatedCompany);
                
                // Get logo URL - first from LogoPath, then from FileService if not available
                if (!string.IsNullOrEmpty(updatedCompany.LogoPath))
                {
                    companyDto.LogoUrl = updatedCompany.LogoPath;
                }
                else
                {
                    var logoUrl = await _fileService.GetLogoUrlAsync(company.Id);
                    companyDto.LogoUrl = logoUrl;
                }

                return ApiResponse<CompanyResponseDto>.SuccessResult(companyDto, "Company updated successfully");
            }
            catch (Exception ex)
            {
                return ApiResponse<CompanyResponseDto>.ErrorResult($"Error occurred while updating company: {ex.Message}");
            }
        }

        public async Task<ApiResponse<bool>> DeleteCompanyAsync(int companyId)
        {
            try
            {
                var company = await _companyRepository.GetByIdAsync(companyId);
                if (company == null)
                {
                    return ApiResponse<bool>.ErrorResult("Company not found");
                }

                // Delete logo file
                await _fileService.DeleteLogoAsync(companyId);

                // Delete company
                var result = await _companyRepository.DeleteAsync(companyId);
                if (result)
                {
                    return ApiResponse<bool>.SuccessResult(true, "Company deleted successfully");
                }
                else
                {
                    return ApiResponse<bool>.ErrorResult("Failed to delete company");
                }
            }
            catch (Exception ex)
            {
                return ApiResponse<bool>.ErrorResult($"Error occurred while deleting company: {ex.Message}");
            }
        }

        public async Task<ApiResponse<bool>> DeactivateCompanyAsync(int companyId)
        {
            try
            {
                var result = await _companyRepository.DeactivateAsync(companyId);
                if (result)
                {
                    return ApiResponse<bool>.SuccessResult(true, "Company deactivated successfully");
                }
                else
                {
                    return ApiResponse<bool>.ErrorResult("Company not found or already deactivated");
                }
            }
            catch (Exception ex)
            {
                return ApiResponse<bool>.ErrorResult($"Error occurred while deactivating company: {ex.Message}");
            }
        }

        public async Task<ApiResponse<bool>> ActivateCompanyAsync(int companyId)
        {
            try
            {
                var result = await _companyRepository.ActivateAsync(companyId);
                if (result)
                {
                    return ApiResponse<bool>.SuccessResult(true, "Company activated successfully");
                }
                else
                {
                    return ApiResponse<bool>.ErrorResult("Company not found or already active");
                }
            }
            catch (Exception ex)
            {
                return ApiResponse<bool>.ErrorResult($"Error occurred while activating company: {ex.Message}");
            }
        }

        public async Task<ApiResponse<List<CompanyResponseDto>>> GetAllCompaniesAsync()
        {
            try
            {
                var companies = await _companyRepository.GetAllAsync();
                var companyDtos = new List<CompanyResponseDto>();

                foreach (var company in companies)
                {
                    var companyDto = _mapper.Map<CompanyResponseDto>(company);
                    
                    // Get logo URL - first from LogoPath, then from FileService if not available
                    if (!string.IsNullOrEmpty(company.LogoPath))
                    {
                        companyDto.LogoUrl = company.LogoPath;
                    }
                    else
                    {
                        var logoUrl = await _fileService.GetLogoUrlAsync(company.Id);
                        companyDto.LogoUrl = logoUrl;
                    }

                    companyDtos.Add(companyDto);
                }

                return ApiResponse<List<CompanyResponseDto>>.SuccessResult(companyDtos);
            }
            catch (Exception ex)
            {
                return ApiResponse<List<CompanyResponseDto>>.ErrorResult($"Error occurred while retrieving companies: {ex.Message}");
            }
        }
    }
} 