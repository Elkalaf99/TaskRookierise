using Microsoft.AspNetCore.Mvc;
using CompanyRegistrationAPI.Models.DTOs;
using CompanyRegistrationAPI.Services.Interfaces;
using CompanyRegistrationAPI.Attributes;

namespace CompanyRegistrationAPI.Controllers
{
    /// <summary>
    /// Controller for file operations
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class FileController : ControllerBase
    {
        private readonly IFileService _fileService;
        private readonly ICompanyService _companyService;

        public FileController(IFileService fileService, ICompanyService companyService)
        {
            _fileService = fileService;
            _companyService = companyService;
        }

        /// <summary>
        /// Upload company logo
        /// </summary>
        /// <param name="file">Logo file</param>
        /// <param name="companyId">Company ID</param>
        /// <returns>Upload result</returns>
        [HttpPost("upload-logo/{companyId}")]
        [JwtAuthorize]
        public async Task<ActionResult<ApiResponse<string>>> UploadLogo(int companyId, IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest(ApiResponse<string>.ErrorResult("No file provided"));
            }

            // Validate file
            var validation = _fileService.ValidateFile(file);
            if (!validation.IsValid)
            {
                return BadRequest(ApiResponse<string>.ErrorResult(validation.ErrorMessage));
            }

            // Check if user has permission to upload for this company
            var userCompanyId = HttpContext.Items["CompanyId"] as int?;
            if (!userCompanyId.HasValue || userCompanyId.Value != companyId)
            {
                return Forbid();
            }

            // Upload file
            var fileName = await _fileService.UploadLogoAsync(file, companyId);
            if (string.IsNullOrEmpty(fileName))
            {
                return BadRequest(ApiResponse<string>.ErrorResult("Failed to upload logo"));
            }

            return Ok(ApiResponse<string>.SuccessResult(fileName, "Logo uploaded successfully"));
        }

        /// <summary>
        /// Delete company logo
        /// </summary>
        /// <param name="companyId">Company ID</param>
        /// <returns>Delete result</returns>
        [HttpDelete("delete-logo/{companyId}")]
        [JwtAuthorize]
        public async Task<ActionResult<ApiResponse<bool>>> DeleteLogo(int companyId)
        {
            // Check if user has permission to delete for this company
            var userCompanyId = HttpContext.Items["CompanyId"] as int?;
            if (!userCompanyId.HasValue || userCompanyId.Value != companyId)
            {
                return Forbid();
            }

            var result = await _fileService.DeleteLogoAsync(companyId);
            if (result)
            {
                return Ok(ApiResponse<bool>.SuccessResult(true, "Logo deleted successfully"));
            }
            else
            {
                return BadRequest(ApiResponse<bool>.ErrorResult("Failed to delete logo or logo not found"));
            }
        }

        /// <summary>
        /// Get company logo URL
        /// </summary>
        /// <param name="companyId">Company ID</param>
        /// <returns>Logo URL</returns>
        [HttpGet("logo/{companyId}")]
        public async Task<ActionResult<ApiResponse<string>>> GetLogoUrl(int companyId)
        {
            var logoUrl = await _fileService.GetLogoUrlAsync(companyId);
            if (string.IsNullOrEmpty(logoUrl))
            {
                return NotFound(ApiResponse<string>.ErrorResult("Logo not found"));
            }

            return Ok(ApiResponse<string>.SuccessResult(logoUrl));
        }

        /// <summary>
        /// Serve logo file
        /// </summary>
        /// <param name="fileName">File name</param>
        /// <returns>Logo file</returns>
        [HttpGet("logo-file/{fileName}")]
        public IActionResult GetLogoFile(string fileName)
        {
            try
            {
                var filePath = Path.Combine("wwwroot/uploads/logos", fileName);
                if (!System.IO.File.Exists(filePath))
                {
                    return NotFound();
                }

                var contentType = GetContentType(fileName);
                return PhysicalFile(filePath, contentType);
            }
            catch
            {
                return NotFound();
            }
        }

        /// <summary>
        /// Get logo by company ID (direct file access)
        /// </summary>
        /// <param name="companyId">Company ID</param>
        /// <returns>Logo file</returns>
        [HttpGet("logo-image/{companyId}")]
        public async Task<IActionResult> GetLogoByCompanyId(int companyId)
        {
            try
            {
                var logoUrl = await _fileService.GetLogoUrlAsync(companyId);
                if (string.IsNullOrEmpty(logoUrl))
                {
                    return NotFound();
                }

                var filePath = Path.Combine("wwwroot/uploads/logos", logoUrl);
                if (!System.IO.File.Exists(filePath))
                {
                    return NotFound();
                }

                var contentType = GetContentType(logoUrl);
                return PhysicalFile(filePath, contentType);
            }
            catch
            {
                return NotFound();
            }
        }

        private string GetContentType(string fileName)
        {
            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            return extension switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                _ => "application/octet-stream"
            };
        }
    }
} 