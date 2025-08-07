using Microsoft.AspNetCore.Mvc;
using CompanyRegistrationAPI.Models.DTOs;

namespace CompanyRegistrationAPI.Controllers
{
    /// <summary>
    /// Controller for home page and API information
    /// </summary>
    [ApiController]
    [Route("[controller]")]
    public class HomeController : ControllerBase
    {
        /// <summary>
        /// Get API information and available endpoints
        /// </summary>
        /// <returns>API information</returns>
        [HttpGet]
        public ActionResult<object> GetApiInfo()
        {
            var apiInfo = new
            {
                Name = "Company Registration API",
                Version = "1.0.0",
                Description = "API for company registration and management system",
                Status = "Running",
                Timestamp = DateTime.UtcNow,
                Endpoints = new
                {
                    Swagger = "/swagger",
                    Health = "/health",
                    Auth = new
                    {
                        Base = "/api/auth",
                        Login = "POST /api/auth/login",
                        SendOTP = "POST /api/auth/send-otp",
                        ValidateOTP = "POST /api/auth/validate-otp",
                        SetPassword = "POST /api/auth/set-password",
                        Logout = "POST /api/auth/logout"
                    },
                    Company = new
                    {
                        Base = "/api/company",
                        SignUp = "POST /api/company/signup",
                        Update = "PUT /api/company/update",
                        GetProfile = "GET /api/company/profile",
                        GetAll = "GET /api/company/all"
                    },
                    File = new
                    {
                        Base = "/api/file",
                        UploadLogo = "POST /api/file/upload-logo",
                        GetLogo = "GET /api/file/logo/{companyId}"
                    },
                    Profile = new
                    {
                        Base = "/api/profile",
                        GetProfile = "GET /api/profile",
                        UpdateProfile = "PUT /api/profile"
                    }
                }
            };

            return Ok(apiInfo);
        }

        /// <summary>
        /// Health check endpoint
        /// </summary>
        /// <returns>Health status</returns>
        [HttpGet("health")]
        public ActionResult<object> HealthCheck()
        {
            return Ok(new
            {
                Status = "Healthy",
                Timestamp = DateTime.UtcNow,
                Environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Unknown"
            });
        }
    }
} 