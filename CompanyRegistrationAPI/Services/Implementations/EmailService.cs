using CompanyRegistrationAPI.Services.Interfaces;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MimeKit;

namespace CompanyRegistrationAPI.Services.Implementations
{
    /// <summary>
    /// Implementation of Email Service with improved logging and error handling
    /// </summary>
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<bool> SendOTPEmailAsync(string email, string otpCode, string companyName)
        {
            try
            {
                _logger.LogInformation("Sending OTP email to {Email} for company {CompanyName}", email, companyName);
                
                var subject = "Email Verification Code";
                var body = GenerateOTPEmailBody(otpCode, companyName);

                var result = await SendEmailAsync(email, subject, body);
                
                if (result)
                {
                    _logger.LogInformation("OTP email sent successfully to {Email}", email);
                }
                else
                {
                    _logger.LogError("Failed to send OTP email to {Email}", email);
                }
                
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending OTP email to {Email}: {Message}", email, ex.Message);
                return false;
            }
        }

        public async Task<bool> SendWelcomeEmailAsync(string email, string companyName)
        {
            try
            {
                _logger.LogInformation("Sending welcome email to {Email} for company {CompanyName}", email, companyName);
                
                var subject = "Welcome to Company Registration System";
                var body = GenerateWelcomeEmailBody(companyName);

                var result = await SendEmailAsync(email, subject, body);
                
                if (result)
                {
                    _logger.LogInformation("Welcome email sent successfully to {Email}", email);
                }
                else
                {
                    _logger.LogError("Failed to send welcome email to {Email}", email);
                }
                
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending welcome email to {Email}: {Message}", email, ex.Message);
                return false;
            }
        }

        private async Task<bool> SendEmailAsync(string toEmail, string subject, string body)
        {
            try
            {
                var emailSettings = _configuration.GetSection("EmailSettings");
                var smtpServer = emailSettings["SmtpServer"];
                var smtpPort = int.Parse(emailSettings["SmtpPort"] ?? "587");
                var smtpUsername = emailSettings["SmtpUsername"];
                var smtpPassword = emailSettings["SmtpPassword"];
                var fromEmail = emailSettings["FromEmail"];
                var fromName = emailSettings["FromName"];

                // Validate email settings
                if (string.IsNullOrEmpty(smtpServer) || string.IsNullOrEmpty(smtpUsername) || 
                    string.IsNullOrEmpty(smtpPassword) || string.IsNullOrEmpty(fromEmail))
                {
                    _logger.LogError("Invalid email configuration settings");
                    return false;
                }

                var email = new MimeMessage();
                email.From.Add(new MailboxAddress(fromName, fromEmail));
                email.To.Add(new MailboxAddress("", toEmail));
                email.Subject = subject;

                var bodyBuilder = new BodyBuilder
                {
                    HtmlBody = body
                };
                email.Body = bodyBuilder.ToMessageBody();

                using (var client = new SmtpClient())
                {
                    // Set timeout for better performance
                    client.Timeout = 30000; // 30 seconds
                    
                    await client.ConnectAsync(smtpServer, smtpPort, SecureSocketOptions.StartTls);
                    await client.AuthenticateAsync(smtpUsername, smtpPassword);
                    await client.SendAsync(email);
                    await client.DisconnectAsync(true);
                }

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending email to {Email}: {Message}", toEmail, ex.Message);
                return false;
            }
        }

        private string GenerateOTPEmailBody(string otpCode, string companyName)
        {
            return $@"
                <!DOCTYPE html>
                <html>
                <head>
                    <meta charset='utf-8'>
                    <title>Email Verification</title>
                    <style>
                        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
                        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
                        .header {{ background-color: #007bff; color: white; padding: 20px; text-align: center; }}
                        .content {{ padding: 20px; background-color: #f8f9fa; }}
                        .otp-code {{ font-size: 24px; font-weight: bold; color: #007bff; text-align: center; padding: 20px; background-color: white; margin: 20px 0; border-radius: 5px; }}
                        .footer {{ text-align: center; padding: 20px; color: #666; font-size: 12px; }}
                    </style>
                </head>
                <body>
                    <div class='container'>
                        <div class='header'>
                            <h1>Email Verification</h1>
                        </div>
                        <div class='content'>
                            <p>Dear {companyName},</p>
                            <p>Thank you for registering with our Company Registration System. To complete your registration, please use the verification code below:</p>
                            
                            <div class='otp-code'>
                                {otpCode}
                            </div>
                            
                            <p><strong>Important:</strong></p>
                            <ul>
                                <li>This code will expire in 10 minutes</li>
                                <li>Do not share this code with anyone</li>
                                <li>If you didn't request this code, please ignore this email</li>
                            </ul>
                            
                            <p>If you have any questions, please contact our support team.</p>
                            
                            <p>Best regards,<br>Company Registration System Team</p>
                        </div>
                        <div class='footer'>
                            <p>This is an automated email. Please do not reply to this message.</p>
                        </div>
                    </div>
                </body>
                </html>";
        }

        private string GenerateWelcomeEmailBody(string companyName)
        {
            return $@"
                <!DOCTYPE html>
                <html>
                <head>
                    <meta charset='utf-8'>
                    <title>Welcome</title>
                    <style>
                        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
                        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
                        .header {{ background-color: #28a745; color: white; padding: 20px; text-align: center; }}
                        .content {{ padding: 20px; background-color: #f8f9fa; }}
                        .footer {{ text-align: center; padding: 20px; color: #666; font-size: 12px; }}
                    </style>
                </head>
                <body>
                    <div class='container'>
                        <div class='header'>
                            <h1>Welcome!</h1>
                        </div>
                        <div class='content'>
                            <p>Dear {companyName},</p>
                            <p>Welcome to the Company Registration System! Your account has been successfully created and verified.</p>
                            
                            <p>You can now:</p>
                            <ul>
                                <li>Log in to your account</li>
                                <li>Manage your company profile</li>
                                <li>Update your information</li>
                                <li>Access all system features</li>
                            </ul>
                            
                            <p>If you have any questions or need assistance, please don't hesitate to contact our support team.</p>
                            
                            <p>Thank you for choosing our platform!</p>
                            
                            <p>Best regards,<br>Company Registration System Team</p>
                        </div>
                        <div class='footer'>
                            <p>This is an automated email. Please do not reply to this message.</p>
                        </div>
                    </div>
                </body>
                </html>";
        }
    }
} 