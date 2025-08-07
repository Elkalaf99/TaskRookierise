using Microsoft.AspNetCore.Mvc;
using CompanyRegistrationAPI.Models.DTOs;
using CompanyRegistrationAPI.Attributes;
using CompanyRegistrationAPI.Services.Interfaces;

namespace CompanyRegistrationAPI.Controllers
{
    /// <summary>
    /// Controller for user profile operations (requires authentication)
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [JwtAuthorize]
    public class ProfileController : ControllerBase
    {
        private readonly ICompanyService _companyService;

        public ProfileController(ICompanyService companyService)
        {
            _companyService = companyService;
        }

        /// <summary>
        /// Get current user profile information
        /// </summary>
        /// <returns>User profile data</returns>
        [HttpGet("me")]
        public ActionResult<ApiResponse<object>> GetProfile()
        {
            var userId = HttpContext.Items["UserId"] as int?;
            var companyId = HttpContext.Items["CompanyId"] as int?;
            var email = HttpContext.Items["Email"] as string;

            if (!userId.HasValue || !companyId.HasValue || string.IsNullOrEmpty(email))
            {
                return Unauthorized(ApiResponse<object>.ErrorResult("Invalid token"));
            }

            var profile = new
            {
                UserId = userId.Value,
                CompanyId = companyId.Value,
                Email = email,
                Message = "Profile retrieved successfully"
            };

            return Ok(ApiResponse<object>.SuccessResult(profile, "Profile retrieved successfully"));
        }

        /// <summary>
        /// Get current user company information
        /// </summary>
        /// <returns>Company information</returns>
        [HttpGet("company")]
        public async Task<ActionResult<ApiResponse<CompanyResponseDto>>> GetCompanyInfo()
        {
            var companyId = HttpContext.Items["CompanyId"] as int?;
            var email = HttpContext.Items["Email"] as string;

            if (!companyId.HasValue || string.IsNullOrEmpty(email))
            {
                return Unauthorized(ApiResponse<CompanyResponseDto>.ErrorResult("Invalid token"));
            }

            var companyResponse = await _companyService.GetCompanyByIdAsync(companyId.Value);
            if (!companyResponse.Success)
            {
                return NotFound(companyResponse);
            }

            return Ok(companyResponse);
        }
    }
} 