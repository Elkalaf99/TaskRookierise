using CompanyRegistrationAPI.Services.Interfaces;
using Microsoft.Extensions.Configuration;

namespace CompanyRegistrationAPI.Services.Implementations
{
    /// <summary>
    /// Implementation of File Service
    /// </summary>
    public class FileService : IFileService
    {
        private readonly IConfiguration _configuration;
        private readonly string _uploadPath;
        private readonly string _allowedExtensions;
        private readonly int _maxFileSizeMB;

        public FileService(IConfiguration configuration)
        {
            _configuration = configuration;
            _uploadPath = _configuration["FileSettings:UploadPath"] ?? "wwwroot/uploads/logos";
            _allowedExtensions = _configuration["FileSettings:AllowedExtensions"] ?? ".jpg,.jpeg,.png,.gif";
            _maxFileSizeMB = int.Parse(_configuration["FileSettings:MaxFileSizeMB"] ?? "5");

            // Create upload directory if it doesn't exist
            if (!Directory.Exists(_uploadPath))
            {
                Directory.CreateDirectory(_uploadPath);
            }
        }

        public async Task<string?> UploadLogoAsync(IFormFile file, int companyId)
        {
            try
            {
                // Validate file
                var validation = ValidateFile(file);
                if (!validation.IsValid)
                {
                    return null;
                }

                // Generate unique filename
                var fileExtension = Path.GetExtension(file.FileName);
                var fileName = $"logo_{companyId}_{DateTime.UtcNow:yyyyMMddHHmmss}{fileExtension}";
                var filePath = Path.Combine(_uploadPath, fileName);

                // Save file
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                return fileName;
            }
            catch (Exception ex)
            {
                // Log error
                Console.WriteLine($"Error uploading logo: {ex.Message}");
                return null;
            }
        }

        public async Task<bool> DeleteLogoAsync(int companyId)
        {
            try
            {
                var logoUrl = await GetLogoUrlAsync(companyId);
                if (string.IsNullOrEmpty(logoUrl))
                {
                    return false;
                }

                var filePath = Path.Combine(_uploadPath, logoUrl);
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting logo: {ex.Message}");
                return false;
            }
        }

        public Task<string?> GetLogoUrlAsync(int companyId)
        {
            try
            {
                var files = Directory.GetFiles(_uploadPath, $"logo_{companyId}_*");
                if (files.Length > 0)
                {
                    // Return the most recent logo
                    var latestFile = files.OrderByDescending(f => File.GetCreationTime(f)).First();
                    return Task.FromResult<string?>(Path.GetFileName(latestFile));
                }

            return Task.FromResult<string?>(null);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting logo URL: {ex.Message}");
                return Task.FromResult<string?>(null);
            }
        }

        public (bool IsValid, string ErrorMessage) ValidateFile(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return (false, "File is empty");
            }

            // Check file size
            var maxSizeBytes = _maxFileSizeMB * 1024 * 1024;
            if (file.Length > maxSizeBytes)
            {
                return (false, $"File size exceeds {_maxFileSizeMB}MB limit");
            }

            // Check file extension
            var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
            var allowedExtensions = _allowedExtensions.Split(',').Select(ext => ext.Trim().ToLowerInvariant());

            if (!allowedExtensions.Contains(fileExtension))
            {
                return (false, $"File type not allowed. Allowed types: {_allowedExtensions}");
            }

            // Check MIME type
            var allowedMimeTypes = new[] { "image/jpeg", "image/jpg", "image/png", "image/gif" };
            if (!allowedMimeTypes.Contains(file.ContentType.ToLowerInvariant()))
            {
                return (false, "Invalid file type");
            }

            return (true, string.Empty);
        }
    }
} 