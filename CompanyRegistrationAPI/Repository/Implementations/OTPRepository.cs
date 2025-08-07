using Microsoft.EntityFrameworkCore;
using CompanyRegistrationAPI.Data.Context;
using CompanyRegistrationAPI.Data.Entities;
using CompanyRegistrationAPI.Repository.Interfaces;

namespace CompanyRegistrationAPI.Repository.Implementations
{
    /// <summary>
    /// Implementation for OTP Repository
    /// </summary>
    public class OTPRepository : IOTPRepository
    {
        private readonly ApplicationDbContext _context;

        public OTPRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<OTP?> GetByIdAsync(int id)
        {
            return await _context.OTPs
                .Include(o => o.Company)
                .FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task<OTP?> GetByEmailAndCodeAsync(string email, string otpCode)
        {
            return await _context.OTPs
                .Include(o => o.Company)
                .FirstOrDefaultAsync(o => o.Email == email && o.OTPCode == otpCode);
        }

        public async Task<OTP?> GetLatestByEmailAsync(string email)
        {
            return await _context.OTPs
                .Include(o => o.Company)
                .Where(o => o.Email == email && !o.IsUsed && o.ExpiresAt > DateTime.UtcNow)
                .OrderByDescending(o => o.CreatedAt)
                .FirstOrDefaultAsync();
        }

        public async Task<OTP?> GetLatestValidOTPAsync(int companyId)
        {
            return await _context.OTPs
                .Include(o => o.Company)
                .Where(o => o.CompanyId == companyId && !o.IsUsed && o.ExpiresAt > DateTime.UtcNow)
                .OrderByDescending(o => o.CreatedAt)
                .FirstOrDefaultAsync();
        }

        public async Task<OTP> CreateAsync(OTP otp)
        {
            _context.OTPs.Add(otp);
            await _context.SaveChangesAsync();
            return otp;
        }

        public async Task<OTP> UpdateAsync(OTP otp)
        {
            _context.OTPs.Update(otp);
            await _context.SaveChangesAsync();
            return otp;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var otp = await _context.OTPs.FindAsync(id);
            if (otp == null)
                return false;

            _context.OTPs.Remove(otp);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteExpiredOTPsAsync()
        {
            var expiredOTPs = await _context.OTPs
                .Where(o => o.ExpiresAt < DateTime.UtcNow)
                .ToListAsync();

            if (expiredOTPs.Any())
            {
                _context.OTPs.RemoveRange(expiredOTPs);
                await _context.SaveChangesAsync();
                return true;
            }

            return false;
        }

        public async Task<bool> IsOTPValidAsync(string email, string otpCode)
        {
            var otp = await _context.OTPs
                .FirstOrDefaultAsync(o => o.Email == email && 
                                        o.OTPCode == otpCode && 
                                        !o.IsUsed && 
                                        o.ExpiresAt > DateTime.UtcNow);

            return otp != null;
        }
    }
} 