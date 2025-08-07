namespace CompanyRegistrationAPI.Services.Interfaces
{
    /// <summary>
    /// Interface for File Service
    /// </summary>
    public interface IFileService
    {
        /// <summary>
        /// Upload company logo
        /// </summary>
        /// <param name="file">Logo file</param>
        /// <param name="companyId">Company ID</param>
        /// <returns>File path if successful, null otherwise</returns>
        Task<string?> UploadLogoAsync(IFormFile file, int companyId);

        /// <summary>
        /// Delete company logo
        /// </summary>
        /// <param name="companyId">Company ID</param>
        /// <returns>True if deleted successfully</returns>
        Task<bool> DeleteLogoAsync(int companyId);

        /// <summary>
        /// Get logo URL
        /// </summary>
        /// <param name="companyId">Company ID</param>
        /// <returns>Logo URL if exists</returns>
        Task<string?> GetLogoUrlAsync(int companyId);

        /// <summary>
        /// Validate file type and size
        /// </summary>
        /// <param name="file">File to validate</param>
        /// <returns>Validation result</returns>
        (bool IsValid, string ErrorMessage) ValidateFile(IFormFile file);
    }
} 