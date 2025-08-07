using CompanyRegistrationAPI.Data.Entities;
using CompanyRegistrationAPI.Services.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Logging;

namespace CompanyRegistrationAPI.Services.Implementations
{
    /// <summary>
    /// Implementation of JWT Service
    /// </summary>
    public class JwtService : IJwtService
    {
        private readonly IConfiguration _configuration;
        private readonly string _secretKey;
        private readonly string _issuer;
        private readonly string _audience;
        private readonly int _expirationInMinutes;
        private readonly ILogger<JwtService> _logger;

        public JwtService(IConfiguration configuration, ILogger<JwtService> logger)
        {
            _configuration = configuration;
            _logger = logger;
            _secretKey = _configuration["JwtSettings:SecretKey"] ?? throw new InvalidOperationException("JWT SecretKey is not configured");
            _issuer = _configuration["JwtSettings:Issuer"] ?? throw new InvalidOperationException("JWT Issuer is not configured");
            _audience = _configuration["JwtSettings:Audience"] ?? throw new InvalidOperationException("JWT Audience is not configured");
            _expirationInMinutes = int.Parse(_configuration["JwtSettings:ExpirationInMinutes"] ?? "60");
        }

        public string GenerateToken(User user, Company company)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_secretKey);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim("CompanyId", company.Id.ToString()),
                new Claim("CompanyName", company.EnglishName),
                new Claim("CompanyArabicName", company.ArabicName),
                new Claim(ClaimTypes.Role, "Company"),
                new Claim("IsEmailVerified", company.IsEmailVerified.ToString())
            };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(_expirationInMinutes),
                Issuer = _issuer,
                Audience = _audience,
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        public bool ValidateToken(string token)
        {
            var result = ValidateTokenWithDetails(token);
            return result.IsValid;
        }

        public (bool IsValid, string? ErrorMessage) ValidateTokenWithDetails(string token)
        {
            if (string.IsNullOrEmpty(token))
                return (false, "Token is null or empty");

            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_secretKey);

            try
            {
                tokenHandler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = true,
                    ValidIssuer = _issuer,
                    ValidateAudience = true,
                    ValidAudience = _audience,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                }, out SecurityToken validatedToken);

                return (true, null);
            }
            catch (SecurityTokenExpiredException)
            {
                return (false, "Token has expired");
            }
            catch (SecurityTokenInvalidSignatureException)
            {
                return (false, "Token signature is invalid");
            }
            catch (SecurityTokenInvalidIssuerException)
            {
                return (false, "Token issuer is invalid");
            }
            catch (SecurityTokenInvalidAudienceException)
            {
                return (false, "Token audience is invalid");
            }
            catch (Exception ex)
            {
                return (false, $"Token validation failed: {ex.Message}");
            }
        }

        public int? GetUserIdFromToken(string token)
        {
            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var jwtToken = tokenHandler.ReadJwtToken(token);

                _logger?.LogInformation("All claims in token: {Claims}", string.Join(", ", jwtToken.Claims.Select(c => $"{c.Type}={c.Value}")));

                // Try multiple claim types for UserId
                var userIdClaim = jwtToken.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier) 
                    ?? jwtToken.Claims.FirstOrDefault(x => x.Type == "nameid");
                
                _logger?.LogInformation("UserId claim found: {UserIdClaim}", userIdClaim?.Value ?? "null");
                
                if (userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId))
                {
                    _logger?.LogInformation("UserId parsed successfully: {UserId}", userId);
                    return userId;
                }

                _logger?.LogWarning("Failed to parse UserId from claim: {UserIdClaim}", userIdClaim?.Value ?? "null");
                return null;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error getting UserId from token");
                return null;
            }
        }

        public int? GetCompanyIdFromToken(string token)
        {
            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var jwtToken = tokenHandler.ReadJwtToken(token);

                var companyIdClaim = jwtToken.Claims.FirstOrDefault(x => x.Type == "CompanyId");
                _logger?.LogInformation("CompanyId claim found: {CompanyIdClaim}", companyIdClaim?.Value ?? "null");
                
                if (companyIdClaim != null && int.TryParse(companyIdClaim.Value, out int companyId))
                {
                    _logger?.LogInformation("CompanyId parsed successfully: {CompanyId}", companyId);
                    return companyId;
                }

                _logger?.LogWarning("Failed to parse CompanyId from claim: {CompanyIdClaim}", companyIdClaim?.Value ?? "null");
                return null;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error getting CompanyId from token");
                return null;
            }
        }

        public string? GetEmailFromToken(string token)
        {
            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var jwtToken = tokenHandler.ReadJwtToken(token);

                // Try multiple claim types for Email
                var emailClaim = jwtToken.Claims.FirstOrDefault(x => x.Type == ClaimTypes.Email)
                    ?? jwtToken.Claims.FirstOrDefault(x => x.Type == "email");
                
                _logger?.LogInformation("Email claim found: {EmailClaim}", emailClaim?.Value ?? "null");
                
                return emailClaim?.Value;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error getting Email from token");
                return null;
            }
        }
    }
} 