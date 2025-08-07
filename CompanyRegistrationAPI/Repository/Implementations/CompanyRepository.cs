using Microsoft.EntityFrameworkCore;
using CompanyRegistrationAPI.Data.Context;
using CompanyRegistrationAPI.Data.Entities;
using CompanyRegistrationAPI.Repository.Interfaces;

namespace CompanyRegistrationAPI.Repository.Implementations
{
    /// <summary>
    /// Implementation for Company Repository
    /// </summary>
    public class CompanyRepository : ICompanyRepository
    {
        private readonly ApplicationDbContext _context;

        public CompanyRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Company?> GetByIdAsync(int id)
        {
            return await _context.Companies
                .Include(c => c.User)
                .Include(c => c.CompanyLogo)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Company?> GetByEmailAsync(string email)
        {
            return await _context.Companies
                .Include(c => c.User)
                .Include(c => c.CompanyLogo)
                .FirstOrDefaultAsync(c => c.Email == email);
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _context.Companies.AnyAsync(c => c.Email == email);
        }

        public async Task<Company> CreateAsync(Company company)
        {
            _context.Companies.Add(company);
            await _context.SaveChangesAsync();
            return company;
        }

        public async Task<Company> UpdateAsync(Company company)
        {
            company.UpdatedAt = DateTime.UtcNow;
            _context.Companies.Update(company);
            await _context.SaveChangesAsync();
            return company;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var company = await _context.Companies.FindAsync(id);
            if (company == null)
                return false;

            _context.Companies.Remove(company);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Company>> GetAllAsync()
        {
            return await _context.Companies
                .Include(c => c.User)
                .Include(c => c.CompanyLogo)
                .ToListAsync();
        }

        public async Task<List<Company>> GetActiveAsync()
        {
            return await _context.Companies
                .Include(c => c.User)
                .Include(c => c.CompanyLogo)
                .Where(c => c.IsActive)
                .ToListAsync();
        }

        public async Task<bool> DeactivateAsync(int id)
        {
            var company = await _context.Companies.FindAsync(id);
            if (company == null)
                return false;

            company.IsActive = false;
            company.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ActivateAsync(int id)
        {
            var company = await _context.Companies.FindAsync(id);
            if (company == null)
                return false;

            company.IsActive = true;
            company.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }
    }
} 