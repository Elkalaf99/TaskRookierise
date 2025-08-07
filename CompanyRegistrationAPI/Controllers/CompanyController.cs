using Microsoft.AspNetCore.Mvc;
using CompanyRegistrationAPI.Models.DTOs;
using CompanyRegistrationAPI.Services.Interfaces;
using CompanyRegistrationAPI.Attributes;

namespace CompanyRegistrationAPI.Controllers
{
    /// <summary>
    /// Controller for managing companies
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class CompanyController : ControllerBase
    {
        private readonly ICompanyService _companyService;

        public CompanyController(ICompanyService companyService)
        {
            _companyService = companyService;
        }

        /// <summary>
        /// Register a new company
        /// </summary>
        /// <param name="signUpDto">Company registration data</param>
        /// <returns>Registration result</returns>
        [HttpPost("signup")]
        public async Task<ActionResult<ApiResponse<CompanySignUpDto>>> SignUp([FromBody] CompanySignUpDto signUpDto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return BadRequest(ApiResponse<CompanySignUpDto>.ErrorResult("Invalid data", errors));
            }

            var result = await _companyService.SignUpAsync(signUpDto);
            
            if (result.Success)
            {
                return Ok(result);
            }
            else
            {
                return BadRequest(result);
            }
        }

        /// <summary>
        /// Get company data by email
        /// </summary>
        /// <param name="email">Email address</param>
        /// <returns>Company data</returns>
        [HttpGet("by-email/{email}")]
        public async Task<ActionResult<ApiResponse<CompanyResponseDto>>> GetByEmail(string email)
        {
            var result = await _companyService.GetCompanyByEmailAsync(email);
            
            if (result.Success)
            {
                return Ok(result);
            }
            else
            {
                return NotFound(result);
            }
        }

        /// <summary>
        /// Get company data by ID
        /// </summary>
        /// <param name="id">Company ID</param>
        /// <returns>Company data</returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<CompanyResponseDto>>> GetById(int id)
        {
            var result = await _companyService.GetCompanyByIdAsync(id);
            
            if (result.Success)
            {
                return Ok(result);
            }
            else
            {
                return NotFound(result);
            }
        }

        /// <summary>
        /// Update company information
        /// </summary>
        /// <param name="id">Company ID</param>
        /// <param name="updateDto">Update data</param>
        /// <returns>Updated company information</returns>
        [HttpPut("{id}")]
        [JwtAuthorize]
        public async Task<ActionResult<ApiResponse<CompanyResponseDto>>> UpdateCompany(int id, [FromBody] CompanyUpdateDto updateDto)
        {
            // Check if user has permission to update this company
            var userCompanyId = HttpContext.Items["CompanyId"] as int?;
            if (!userCompanyId.HasValue || userCompanyId.Value != id)
            {
                return Forbid();
            }

            var result = await _companyService.UpdateCompanyAsync(id, updateDto);
            
            if (result.Success)
            {
                return Ok(result);
            }
            else
            {
                return BadRequest(result);
            }
        }

        /// <summary>
        /// Delete company
        /// </summary>
        /// <param name="id">Company ID</param>
        /// <returns>Delete result</returns>
        [HttpDelete("{id}")]
        [JwtAuthorize]
        public async Task<ActionResult<ApiResponse<bool>>> DeleteCompany(int id)
        {
            // Check if user has permission to delete this company
            var userCompanyId = HttpContext.Items["CompanyId"] as int?;
            if (!userCompanyId.HasValue || userCompanyId.Value != id)
            {
                return Forbid();
            }

            var result = await _companyService.DeleteCompanyAsync(id);
            
            if (result.Success)
            {
                return Ok(result);
            }
            else
            {
                return BadRequest(result);
            }
        }

        /// <summary>
        /// Deactivate company
        /// </summary>
        /// <param name="id">Company ID</param>
        /// <returns>Deactivation result</returns>
        [HttpPost("{id}/deactivate")]
        [JwtAuthorize]
        public async Task<ActionResult<ApiResponse<bool>>> DeactivateCompany(int id)
        {
            // Check if user has permission to deactivate this company
            var userCompanyId = HttpContext.Items["CompanyId"] as int?;
            if (!userCompanyId.HasValue || userCompanyId.Value != id)
            {
                return Forbid();
            }

            var result = await _companyService.DeactivateCompanyAsync(id);
            
            if (result.Success)
            {
                return Ok(result);
            }
            else
            {
                return BadRequest(result);
            }
        }

        /// <summary>
        /// Activate company
        /// </summary>
        /// <param name="id">Company ID</param>
        /// <returns>Activation result</returns>
        [HttpPost("{id}/activate")]
        [JwtAuthorize]
        public async Task<ActionResult<ApiResponse<bool>>> ActivateCompany(int id)
        {
            // Check if user has permission to activate this company
            var userCompanyId = HttpContext.Items["CompanyId"] as int?;
            if (!userCompanyId.HasValue || userCompanyId.Value != id)
            {
                return Forbid();
            }

            var result = await _companyService.ActivateCompanyAsync(id);
            
            if (result.Success)
            {
                return Ok(result);
            }
            else
            {
                return BadRequest(result);
            }
        }

        /// <summary>
        /// Get all companies (Admin only)
        /// </summary>
        /// <returns>List of all companies</returns>
        [HttpGet("all")]
        [JwtAuthorize]
        public async Task<ActionResult<ApiResponse<List<CompanyResponseDto>>>> GetAllCompanies()
        {
            var result = await _companyService.GetAllCompaniesAsync();
            
            if (result.Success)
            {
                return Ok(result);
            }
            else
            {
                return BadRequest(result);
            }
        }
    }
} 