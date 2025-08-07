using AutoMapper;
using CompanyRegistrationAPI.Data.Entities;
using CompanyRegistrationAPI.Models.DTOs;
using CompanyRegistrationAPI.Repository.Interfaces;
using CompanyRegistrationAPI.Services.Interfaces;
using Microsoft.Extensions.Logging;
using System.Security.Cryptography;
using System.Text;

namespace CompanyRegistrationAPI.Services.Implementations
{
    /// <summary>
    /// Implementation of Authentication Service with improved security and logging
    /// </summary>
    public class AuthService : IAuthService
    {
        private readonly ICompanyRepository _companyRepository;
        private readonly IUserRepository _userRepository;
        private readonly IOTPRepository _otpRepository;
        private readonly IEmailService _emailService;
        private readonly IJwtService _jwtService;
        private readonly IMapper _mapper;
        private readonly ILogger<AuthService> _logger;

        // Rate limiting dictionary - in production, use Redis or database
        private static readonly Dictionary<string, DateTime> _otpRequestHistory = new();
        private static readonly object _lockObject = new();

        public AuthService(
            ICompanyRepository companyRepository,
            IUserRepository userRepository,
            IOTPRepository otpRepository,
            IEmailService emailService,
            IJwtService jwtService,
            IMapper mapper,
            ILogger<AuthService> logger)
        {
            _companyRepository = companyRepository;
            _userRepository = userRepository;
            _otpRepository = otpRepository;
            _emailService = emailService;
            _jwtService = jwtService;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ApiResponse<TokenResponseDto>> LoginAsync(LoginDto loginDto)
        {
            try
            {
                // Get company by email
                var company = await _companyRepository.GetByEmailAsync(loginDto.Email);
                if (company == null)
                {
                    return ApiResponse<TokenResponseDto>.ErrorResult("Invalid email or password");
                }

                // Get user associated with company
                var user = await _userRepository.GetByCompanyIdAsync(company.Id);
                if (user == null)
                {
                    return ApiResponse<TokenResponseDto>.ErrorResult("User account not found");
                }

                // Verify password
                if (!VerifyPassword(loginDto.Password, user.PasswordHash))
                {
                    return ApiResponse<TokenResponseDto>.ErrorResult("Invalid email or password");
                }

                // Check if user is active
                if (!user.IsActive)
                {
                    return ApiResponse<TokenResponseDto>.ErrorResult("Account is deactivated");
                }

                // Generate JWT token
                var token = _jwtService.GenerateToken(user, company);

                var tokenResponse = new TokenResponseDto
                {
                    Token = token,
                    ExpiresInMinutes = 60, // This should come from configuration
                    UserId = user.Id,
                    CompanyId = company.Id,
                    Email = user.Email,
                    CompanyName = company.EnglishName,
                    CompanyArabicName = company.ArabicName,
                    TokenType = "Bearer"
                };

                return ApiResponse<TokenResponseDto>.SuccessResult(tokenResponse, "Login successful");
            }
            catch (Exception ex)
            {
                return ApiResponse<TokenResponseDto>.ErrorResult($"Error occurred during login: {ex.Message}");
            }
        }

        public async Task<ApiResponse<bool>> ValidateOTPAsync(OTPValidationDto otpDto)
        {
            try
            {
                // Get company by email
                var company = await _companyRepository.GetByEmailAsync(otpDto.Email);
                if (company == null)
                {
                    return ApiResponse<bool>.ErrorResult("Company not found");
                }

                // Get latest valid OTP for the company
                var otp = await _otpRepository.GetLatestValidOTPAsync(company.Id);
                if (otp == null)
                {
                    return ApiResponse<bool>.ErrorResult("No valid OTP found");
                }

                // Check if OTP is expired
                if (otp.ExpiresAt < DateTime.UtcNow)
                {
                    return ApiResponse<bool>.ErrorResult("OTP has expired");
                }

                // Check if OTP is already used
                if (otp.IsUsed)
                {
                    return ApiResponse<bool>.ErrorResult("OTP has already been used");
                }

                // Validate OTP code
                if (otp.OTPCode != otpDto.OTPCode)
                {
                    return ApiResponse<bool>.ErrorResult("Invalid OTP code");
                }

                // Don't consume the OTP here, just validate it
                return ApiResponse<bool>.SuccessResult(true, "OTP validated successfully");
            }
            catch (Exception ex)
            {
                return ApiResponse<bool>.ErrorResult($"Error occurred during OTP validation: {ex.Message}");
            }
        }

        public async Task<ApiResponse<bool>> SetPasswordAsync(SetPasswordDto setPasswordDto)
        {
            try
            {
                // Get company by email
                var company = await _companyRepository.GetByEmailAsync(setPasswordDto.Email);
                if (company == null)
                {
                    return ApiResponse<bool>.ErrorResult("Company not found");
                }

                // Validate OTP first
                var otp = await _otpRepository.GetLatestValidOTPAsync(company.Id);
                if (otp == null)
                {
                    return ApiResponse<bool>.ErrorResult("No valid OTP found");
                }
                if (otp.ExpiresAt < DateTime.UtcNow)
                {
                    return ApiResponse<bool>.ErrorResult("OTP has expired");
                }
                if (otp.IsUsed)
                {
                    return ApiResponse<bool>.ErrorResult("OTP has already been used");
                }
                if (otp.OTPCode != setPasswordDto.OTPCode)
                {
                    return ApiResponse<bool>.ErrorResult("Invalid OTP code");
                }

                // Consume the OTP here only
                otp.IsUsed = true;
                await _otpRepository.UpdateAsync(otp);

                // Hash the new password
                var passwordHash = HashPassword(setPasswordDto.NewPassword);

                // Check if user already exists
                var existingUser = await _userRepository.GetByCompanyIdAsync(company.Id);
                if (existingUser != null)
                {
                    // Update existing user password
                    existingUser.PasswordHash = passwordHash;
                    existingUser.UpdatedAt = DateTime.UtcNow;
                    await _userRepository.UpdateAsync(existingUser);
                }
                else
                {
                    // Create new user
                    var newUser = new User
                    {
                        CompanyId = company.Id,
                        Email = company.Email,
                        PasswordHash = passwordHash,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    };
                    await _userRepository.CreateAsync(newUser);
                }

                // Mark company email as verified
                company.IsEmailVerified = true;
                company.UpdatedAt = DateTime.UtcNow;
                await _companyRepository.UpdateAsync(company);

                return ApiResponse<bool>.SuccessResult(true, "Password set successfully");
            }
            catch (Exception ex)
            {
                return ApiResponse<bool>.ErrorResult($"Error occurred during password set: {ex.Message}");
            }
        }

        public async Task<ApiResponse<bool>> SendOTPAsync(string email)
        {
            try
            {
                _logger.LogInformation("OTP request received for email: {Email}", email);

                // Rate limiting check
                if (!CheckRateLimit(email))
                {
                    _logger.LogWarning("Rate limit exceeded for email: {Email}", email);
                    return ApiResponse<bool>.ErrorResult("Too many OTP requests. Please wait 2 minutes before requesting another code.");
                }

                // Get company by email
                var company = await _companyRepository.GetByEmailAsync(email);
                if (company == null)
                {
                    _logger.LogWarning("OTP request for non-existent company email: {Email}", email);
                    return ApiResponse<bool>.ErrorResult("Company not found");
                }

                // Check if there's a recent valid OTP that hasn't expired
                var recentOTP = await _otpRepository.GetLatestValidOTPAsync(company.Id);
                if (recentOTP != null && recentOTP.ExpiresAt > DateTime.UtcNow && !recentOTP.IsUsed)
                {
                    var timeRemaining = recentOTP.ExpiresAt - DateTime.UtcNow;
                    if (timeRemaining.TotalMinutes > 8) // If more than 8 minutes remaining
                    {
                        _logger.LogInformation("Recent valid OTP exists for {Email}, time remaining: {TimeRemaining} minutes", 
                            email, timeRemaining.TotalMinutes);
                        return ApiResponse<bool>.ErrorResult($"A valid OTP code was recently sent. Please wait {Math.Ceiling(timeRemaining.TotalMinutes)} minutes before requesting a new one.");
                    }
                }

                // Generate secure OTP code (6 digits)
                var otpCode = GenerateSecureOTPCode();

                // Create OTP entity
                var otp = new OTP
                {
                    CompanyId = company.Id,
                    Email = company.Email,
                    OTPCode = otpCode,
                    IsUsed = false,
                    ExpiresAt = DateTime.UtcNow.AddMinutes(10), // OTP expires in 10 minutes
                    CreatedAt = DateTime.UtcNow
                };

                // Save OTP to database
                await _otpRepository.CreateAsync(otp);
                _logger.LogInformation("OTP created and saved for company {CompanyId}", company.Id);

                // Send OTP via email
                var emailSent = await _emailService.SendOTPEmailAsync(email, otpCode, company.EnglishName);
                
                if (emailSent)
                {
                    _logger.LogInformation("OTP sent successfully to {Email} for company {CompanyName}", email, company.EnglishName);
                    return ApiResponse<bool>.SuccessResult(true, "OTP sent successfully");
                }
                else
                {
                    _logger.LogError("Failed to send OTP email to {Email}", email);
                    return ApiResponse<bool>.ErrorResult("Failed to send OTP. Please try again later.");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while sending OTP to {Email}: {Message}", email, ex.Message);
                return ApiResponse<bool>.ErrorResult($"Error occurred while sending OTP: {ex.Message}");
            }
        }

        public Task<ApiResponse<bool>> LogoutAsync(string token)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(token))
                {
                    return Task.FromResult(ApiResponse<bool>.ErrorResult("Token is required"));
                }

                // Validate token format
                if (!token.StartsWith("Bearer "))
                {
                    token = "Bearer " + token;
                }

                // Extract token without "Bearer " prefix
                var actualToken = token.Replace("Bearer ", "");

                // Validate JWT token
                var tokenValidationResult = _jwtService.ValidateTokenWithDetails(actualToken);
                if (!tokenValidationResult.IsValid)
                {
                    return Task.FromResult(ApiResponse<bool>.ErrorResult($"Invalid token: {tokenValidationResult.ErrorMessage}"));
                }

                // TODO: Add token to blacklist in database or cache
                // For now, we'll just validate the token and return success
                // In a production environment, you should:
                // 1. Add token to Redis cache with expiration
                // 2. Or add to database blacklist table
                // 3. Check blacklist in JWT middleware

                _logger.LogInformation("User logged out successfully. Token: {TokenPrefix}...", 
                    actualToken.Length > 10 ? actualToken.Substring(0, 10) : actualToken);

                return Task.FromResult(ApiResponse<bool>.SuccessResult(true, "Logout successful"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during logout: {Message}", ex.Message);
                return Task.FromResult(ApiResponse<bool>.ErrorResult($"Error occurred during logout: {ex.Message}"));
            }
        }

        #region Private Methods

        private bool CheckRateLimit(string email)
        {
            lock (_lockObject)
            {
                // Clean up old entries (older than 2 minutes)
                var cutoffTime = DateTime.UtcNow.AddMinutes(-2);
                var keysToRemove = _otpRequestHistory.Where(kvp => kvp.Value < cutoffTime).Select(kvp => kvp.Key).ToList();
                foreach (var key in keysToRemove)
                {
                    _otpRequestHistory.Remove(key);
                }

                // Check if email has requested OTP recently
                if (_otpRequestHistory.ContainsKey(email))
                {
                    var lastRequest = _otpRequestHistory[email];
                    if (DateTime.UtcNow - lastRequest < TimeSpan.FromMinutes(2))
                    {
                        return false; // Rate limit exceeded
                    }
                }

                // Add current request
                _otpRequestHistory[email] = DateTime.UtcNow;
                return true;
            }
        }

        private string GenerateSecureOTPCode()
        {
            // Use cryptographically secure random number generator
            using (var rng = RandomNumberGenerator.Create())
            {
                var bytes = new byte[4];
                rng.GetBytes(bytes);
                var number = BitConverter.ToUInt32(bytes, 0);
                return (number % 900000 + 100000).ToString(); // Ensures 6 digits starting from 100000
            }
        }

        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashedBytes);
            }
        }

        private bool VerifyPassword(string password, string hash)
        {
            var hashedPassword = HashPassword(password);
            return hashedPassword == hash;
        }

        #endregion
    }
} 