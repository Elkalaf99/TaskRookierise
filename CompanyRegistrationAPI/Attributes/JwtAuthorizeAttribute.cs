using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using CompanyRegistrationAPI.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace CompanyRegistrationAPI.Attributes
{

    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class JwtAuthorizeAttribute : Attribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var logger = context.HttpContext.RequestServices.GetService<ILogger<JwtAuthorizeAttribute>>();
            var jwtService = context.HttpContext.RequestServices.GetService<IJwtService>();
            
            if (jwtService == null)
            {
                logger?.LogError("JWT Service is null");
                context.Result = new UnauthorizedResult();
                return;
            }

            var token = ExtractTokenFromHeader(context.HttpContext.Request);
            if (string.IsNullOrEmpty(token))
            {
                logger?.LogError("Token is null or empty");
                context.Result = new UnauthorizedResult();
                return;
            }

            logger?.LogInformation("Validating token: {TokenPrefix}...", token.Length > 10 ? token.Substring(0, 10) : token);

            var validationResult = jwtService.ValidateTokenWithDetails(token);
            if (!validationResult.IsValid)
            {
                logger?.LogError("Token validation failed: {ErrorMessage}", validationResult.ErrorMessage);
                context.Result = new UnauthorizedResult();
                return;
            }

            var userId = jwtService.GetUserIdFromToken(token);
            var companyId = jwtService.GetCompanyIdFromToken(token);
            var email = jwtService.GetEmailFromToken(token);

            logger?.LogInformation("Token validated successfully. UserId: {UserId}, CompanyId: {CompanyId}, Email: {Email}", userId, companyId, email);

            context.HttpContext.Items["UserId"] = userId;
            context.HttpContext.Items["CompanyId"] = companyId;
            context.HttpContext.Items["Email"] = email;
        }

        private string? ExtractTokenFromHeader(HttpRequest request)
        {
            var authorizationHeader = request.Headers["Authorization"].FirstOrDefault();
            if (string.IsNullOrEmpty(authorizationHeader) || !authorizationHeader.StartsWith("Bearer "))
            {
                return null;
            }

            return authorizationHeader.Substring("Bearer ".Length);
        }
    }
} 