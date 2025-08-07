using CompanyRegistrationAPI.Data.Entities;

namespace CompanyRegistrationAPI.Repository.Interfaces
{
    /// <summary>
    /// Interface for User Repository
    /// </summary>
    public interface IUserRepository
    {
        Task<User?> GetByIdAsync(int id);
        Task<User?> GetByEmailAsync(string email);
        Task<User?> GetByCompanyIdAsync(int companyId);
        Task<bool> EmailExistsAsync(string email);
        Task<User> CreateAsync(User user);
        Task<User> UpdateAsync(User user);
        Task<bool> DeleteAsync(int id);
    }
} 