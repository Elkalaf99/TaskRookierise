using CompanyRegistrationAPI.Models.DTOs;

namespace CompanyRegistrationAPI.Services.Interfaces
{
    /// <summary>
    /// Interface for Company Service
    /// </summary>
    public interface ICompanyService
    {
        Task<ApiResponse<CompanySignUpDto>> SignUpAsync(CompanySignUpDto signUpDto);
        Task<ApiResponse<CompanyResponseDto>> GetCompanyByEmailAsync(string email);
        Task<ApiResponse<CompanyResponseDto>> GetCompanyByIdAsync(int id);
        Task<ApiResponse<CompanyResponseDto>> UpdateCompanyAsync(int companyId, CompanyUpdateDto updateDto);
        Task<ApiResponse<bool>> DeleteCompanyAsync(int companyId);
        Task<ApiResponse<bool>> DeactivateCompanyAsync(int companyId);
        Task<ApiResponse<bool>> ActivateCompanyAsync(int companyId);
        Task<ApiResponse<List<CompanyResponseDto>>> GetAllCompaniesAsync();
    }
} 