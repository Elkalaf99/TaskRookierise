using CompanyRegistrationAPI.Data.Entities;

namespace CompanyRegistrationAPI.Repository.Interfaces
{
    /// <summary>
    /// Interface for Company Repository
    /// </summary>
    public interface ICompanyRepository
    {
        Task<Company?> GetByIdAsync(int id);
        Task<Company?> GetByEmailAsync(string email);
        Task<bool> EmailExistsAsync(string email);
        Task<Company> CreateAsync(Company company);
        Task<Company> UpdateAsync(Company company);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<Company>> GetAllAsync();
        Task<List<Company>> GetActiveAsync();
        Task<bool> DeactivateAsync(int id);
        Task<bool> ActivateAsync(int id);
    }
} 