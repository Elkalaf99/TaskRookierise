using Microsoft.AspNetCore.Mvc;
using CompanyRegistrationAPI.Models.DTOs;
using CompanyRegistrationAPI.Services.Interfaces;
using FluentValidation;
using CompanyRegistrationAPI.Models.Validators;

namespace CompanyRegistrationAPI.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IValidator<LoginDto> _loginValidator;
        private readonly IValidator<OTPValidationDto> _otpValidator;
        private readonly IValidator<SetPasswordDto> _setPasswordValidator;

        public AuthController(
            IAuthService authService,
            IValidator<LoginDto> loginValidator,
            IValidator<OTPValidationDto> otpValidator,
            IValidator<SetPasswordDto> setPasswordValidator)
        {
            _authService = authService;
            _loginValidator = loginValidator;
            _otpValidator = otpValidator;
            _setPasswordValidator = setPasswordValidator;
        }

        /// <summary>
        /// User login
        /// </summary>
        /// <param name="loginDto">Login credentials</param>
        /// <returns>JWT token response</returns>
        [HttpPost("login")]
        public async Task<ActionResult<ApiResponse<TokenResponseDto>>> Login([FromBody] LoginDto loginDto)
        {
            // Validate input
            var validationResult = await _loginValidator.ValidateAsync(loginDto);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                return BadRequest(ApiResponse<TokenResponseDto>.ErrorResult("Invalid data", errors));
            }

            var result = await _authService.LoginAsync(loginDto);
            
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
        /// Validate OTP code
        /// </summary>
        /// <param name="otpDto">OTP validation data</param>
        /// <returns>Validation result</returns>
        [HttpPost("validate-otp")]
        public async Task<ActionResult<ApiResponse<bool>>> ValidateOTP([FromBody] OTPValidationDto otpDto)
        {
            // Validate input
            var validationResult = await _otpValidator.ValidateAsync(otpDto);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                return BadRequest(ApiResponse<bool>.ErrorResult("Invalid data", errors));
            }

            var result = await _authService.ValidateOTPAsync(otpDto);
            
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
        /// Set password after OTP validation
        /// </summary>
        /// <param name="setPasswordDto">Password setting data</param>
        /// <returns>Setting result</returns>
        [HttpPost("set-password")]
        public async Task<ActionResult<ApiResponse<bool>>> SetPassword([FromBody] SetPasswordDto setPasswordDto)
        {
            // Validate input
            var validationResult = await _setPasswordValidator.ValidateAsync(setPasswordDto);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                return BadRequest(ApiResponse<bool>.ErrorResult("Invalid data", errors));
            }

            var result = await _authService.SetPasswordAsync(setPasswordDto);
            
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
        /// Send OTP to email
        /// </summary>
        /// <param name="email">Email address</param>
        /// <returns>Sending result</returns>
        [HttpPost("send-otp")]
        public async Task<ActionResult<ApiResponse<bool>>> SendOTP([FromBody] string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return BadRequest(ApiResponse<bool>.ErrorResult("Email address is required"));
            }

            var result = await _authService.SendOTPAsync(email);
            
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
        /// User logout
        /// </summary>
        /// <param name="token">JWT token</param>
        /// <returns>Logout result</returns>
        [HttpPost("logout")]
        public async Task<ActionResult<ApiResponse<bool>>> Logout([FromBody] string token)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                return BadRequest(ApiResponse<bool>.ErrorResult("Token is required"));
            }

            var result = await _authService.LogoutAsync(token);
            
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