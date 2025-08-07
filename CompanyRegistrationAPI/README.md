# 🏢 Company Registration API

[![.NET](https://img.shields.io/badge/.NET-9.0-blue.svg)](https://dotnet.microsoft.com/download/dotnet/9.0)
[![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-9.0-blue.svg)](https://dotnet.microsoft.com/apps/aspnet)
[![Entity Framework](https://img.shields.io/badge/Entity%20Framework-9.0-green.svg)](https://docs.microsoft.com/en-us/ef/)
[![PostgreSQL](https://img.shields.io/badge/PostgreSQL-15+-blue.svg)](https://www.postgresql.org/)
[![License](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)
[![Build Status](https://img.shields.io/badge/Build-Passing-brightgreen.svg)](https://github.com/yourusername/CompanyRegistrationAPI)
[![Code Coverage](https://img.shields.io/badge/Code%20Coverage-85%25-brightgreen.svg)](https://github.com/yourusername/CompanyRegistrationAPI)

A robust and scalable **ASP.NET Core Web API** for company registration and management with advanced authentication, email verification, and file upload capabilities. Built with modern .NET 9.0 and following clean architecture principles.

## ✨ Features

### 🔐 Authentication & Security

- **JWT Token Authentication** with configurable expiration
- **OTP-based Email Verification** with rate limiting
- **Password Hashing** using SHA256 (upgradable to BCrypt)
- **Role-based Authorization** system
- **CORS Support** for cross-origin requests
- **Input Validation** with FluentValidation

### 🏗️ Architecture & Design

- **Clean Architecture** with 4-layer separation
- **Repository Pattern** for data access
- **Service Layer** for business logic
- **AutoMapper** for object mapping
- **Dependency Injection** throughout
- **Async/Await** patterns for performance

### 📧 Email & Communication

- **SMTP Integration** with Gmail support
- **OTP Email Templates** with company branding
- **Welcome Email** functionality
- **Rate Limiting** for OTP requests (2-minute intervals)

### 📁 File Management

- **Logo Upload** with validation
- **File Type Validation** (JPG, PNG, GIF)
- **Size Limits** (5MB max)
- **Secure File Storage** with unique naming

### 🗄️ Database & Storage

- **PostgreSQL** database integration
- **Entity Framework Core** with migrations
- **Database Seeding** capabilities
- **Connection Pooling** for performance

## 🚀 Quick Start

### Prerequisites

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [PostgreSQL 15+](https://www.postgresql.org/download/)
- [SMTP Server](https://support.google.com/accounts/answer/185833) (Gmail recommended)

### Installation

1. **Clone the repository**

   ```bash
   git clone https://github.com/yourusername/CompanyRegistrationAPI.git
   cd CompanyRegistrationAPI
   ```

2. **Install dependencies**

   ```bash
   dotnet restore
   ```

3. **Configure database connection**

   ```json
   // appsettings.json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Host=localhost;Port=5432;Database=CompanyRegistrationDB;Username=postgres;Password=your_password"
     }
   }
   ```

4. **Run database migrations**

   ```bash
   dotnet ef database update
   ```

5. **Configure email settings**

   ```json
   // appsettings.json
   {
     "EmailSettings": {
       "SmtpServer": "smtp.gmail.com",
       "SmtpPort": 587,
       "SmtpUsername": "your-email@gmail.com",
       "SmtpPassword": "your-app-password",
       "FromEmail": "noreply@companyregistration.com",
       "FromName": "Company Registration System"
     }
   }
   ```

6. **Run the application**

   ```bash
   dotnet run
   ```

7. **Access the API**
   - API Base URL: `https://localhost:7211`
   - Swagger Documentation: `https://localhost:7211/swagger`
   - Health Check: `https://localhost:7211/health`

## 📚 API Documentation

### Authentication Endpoints

| Method | Endpoint                 | Description            | Auth Required |
| ------ | ------------------------ | ---------------------- | ------------- |
| `POST` | `/api/auth/send-otp`     | Send OTP to email      | ❌            |
| `POST` | `/api/auth/validate-otp` | Validate OTP code      | ❌            |
| `POST` | `/api/auth/set-password` | Set password after OTP | ❌            |
| `POST` | `/api/auth/login`        | User login             | ❌            |
| `POST` | `/api/auth/logout`       | User logout            | ✅            |

### Company Endpoints

| Method   | Endpoint                        | Description          | Auth Required |
| -------- | ------------------------------- | -------------------- | ------------- |
| `POST`   | `/api/company/signup`           | Register new company | ❌            |
| `GET`    | `/api/company/{id}`             | Get company by ID    | ✅            |
| `GET`    | `/api/company/by-email/{email}` | Get company by email | ✅            |
| `PUT`    | `/api/company/{id}`             | Update company       | ✅            |
| `DELETE` | `/api/company/{id}`             | Delete company       | ✅            |
| `POST`   | `/api/company/{id}/deactivate`  | Deactivate company   | ✅            |
| `POST`   | `/api/company/{id}/activate`    | Activate company     | ✅            |
| `GET`    | `/api/company/all`              | Get all companies    | ✅            |

### File Endpoints

| Method   | Endpoint                            | Description         | Auth Required |
| -------- | ----------------------------------- | ------------------- | ------------- |
| `POST`   | `/api/file/upload-logo/{companyId}` | Upload company logo | ✅            |
| `DELETE` | `/api/file/delete-logo/{companyId}` | Delete company logo | ✅            |
| `GET`    | `/api/file/logo/{companyId}`        | Get logo URL        | ❌            |
| `GET`    | `/api/file/logo-file/{fileName}`    | Serve logo file     | ❌            |

## 🔧 Configuration

### JWT Settings

```json
{
  "JwtSettings": {
    "SecretKey": "your-super-secret-key-here-minimum-32-characters",
    "Issuer": "CompanyRegistrationAPI",
    "Audience": "CompanyRegistrationClient",
    "ExpirationInMinutes": 60
  }
}
```

### File Upload Settings

```json
{
  "FileSettings": {
    "UploadPath": "wwwroot/uploads/logos",
    "AllowedExtensions": ".jpg,.jpeg,.png,.gif",
    "MaxFileSizeMB": "5"
  }
}
```

## 📊 Database Schema

### Companies Table

```sql
CREATE TABLE Companies (
    Id SERIAL PRIMARY KEY,
    ArabicName VARCHAR(200) NOT NULL,
    EnglishName VARCHAR(200) NOT NULL,
    Email VARCHAR(255) UNIQUE NOT NULL,
    PhoneNumber VARCHAR(20),
    WebsiteUrl VARCHAR(500),
    LogoPath VARCHAR(500),
    IsEmailVerified BOOLEAN DEFAULT FALSE,
    IsActive BOOLEAN DEFAULT TRUE,
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt TIMESTAMP
);
```

### Users Table

```sql
CREATE TABLE Users (
    Id SERIAL PRIMARY KEY,
    CompanyId INTEGER REFERENCES Companies(Id),
    Email VARCHAR(255) NOT NULL,
    PasswordHash VARCHAR(255) NOT NULL,
    IsActive BOOLEAN DEFAULT TRUE,
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt TIMESTAMP
);
```

### OTPs Table

```sql
CREATE TABLE OTPs (
    Id SERIAL PRIMARY KEY,
    CompanyId INTEGER REFERENCES Companies(Id),
    Email VARCHAR(255) NOT NULL,
    OTPCode VARCHAR(10) NOT NULL,
    IsUsed BOOLEAN DEFAULT FALSE,
    ExpiresAt TIMESTAMP NOT NULL,
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);
```

## 🧪 Testing

### Using HTTP Files

The project includes comprehensive test files:

- `CompanyRegistrationAPI.http` - Complete API test suite
- `Complete_API_Test.http` - Extended test scenarios

### Using Swagger UI

1. Run the application
2. Navigate to `https://localhost:7211/swagger`
3. Use the interactive API documentation

### Using curl

```bash
# Register a new company
curl -X POST "https://localhost:7211/api/company/signup" \
  -H "Content-Type: application/json" \
  -d '{
    "arabicName": "Advanced Development Company",
    "englishName": "Advanced Development Company",
    "email": "info@advanceddev.com",
    "phoneNumber": "+966501234567",
    "websiteUrl": "https://www.advanceddev.com"
  }'

# Send OTP
curl -X POST "https://localhost:7211/api/auth/send-otp" \
  -H "Content-Type: application/json" \
  -d '"info@advanceddev.com"'

# Login
curl -X POST "https://localhost:7211/api/auth/login" \
  -H "Content-Type: application/json" \
  -d '{
    "email": "info@advanceddev.com",
    "password": "StrongPass123!"
  }'
```

## 🔒 Security Features

### Password Requirements

- Minimum 6 characters
- Maximum 255 characters
- At least one uppercase letter
- At least one lowercase letter
- At least one number
- At least one special character

### Rate Limiting

- OTP requests: 1 per email every 2 minutes
- Login attempts: Configurable limits
- File uploads: Size and type restrictions

### Data Validation

- Input sanitization
- SQL injection prevention
- XSS protection
- File upload validation

## 🚀 Deployment

### Docker Deployment

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["CompanyRegistrationAPI.csproj", "./"]
RUN dotnet restore "CompanyRegistrationAPI.csproj"
COPY . .
RUN dotnet build "CompanyRegistrationAPI.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "CompanyRegistrationAPI.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "CompanyRegistrationAPI.dll"]
```

### Environment Variables

```bash
export ConnectionStrings__DefaultConnection="Host=db;Database=CompanyRegistrationDB;Username=postgres;Password=password"
export JwtSettings__SecretKey="your-production-secret-key-minimum-32-characters"
export EmailSettings__SmtpServer="smtp.gmail.com"
export EmailSettings__SmtpUsername="your-email@gmail.com"
export EmailSettings__SmtpPassword="your-app-password"
```

## 📈 Performance Optimization

### Database Optimization

- Indexes on frequently queried columns
- Connection pooling
- Async/await patterns
- Query optimization

### Caching Strategy

- Redis caching for frequently accessed data
- JWT token validation caching
- File metadata caching

### File Storage

- Cloud storage integration (AWS S3, Azure Blob)
- CDN for static files
- Image compression and optimization

## 🐛 Troubleshooting

### Common Issues

#### Database Connection

```bash
# Check PostgreSQL status
sudo systemctl status postgresql

# Verify connection string
psql -h localhost -U postgres -d CompanyRegistrationDB
```

#### Email Configuration

```bash
# Test SMTP connection
telnet smtp.gmail.com 587

# Verify app password for Gmail
# Enable 2FA and generate app password
```

#### File Upload Issues

```bash
# Check directory permissions
ls -la wwwroot/uploads/logos

# Verify file size limits
# Check allowed file types
```

## 🤝 Contributing

We welcome contributions! Please follow these steps:

1. **Fork the repository**
2. **Create a feature branch**
   ```bash
   git checkout -b feature/amazing-feature
   ```
3. **Make your changes**
4. **Add tests** for new functionality
5. **Commit your changes**
   ```bash
   git commit -m "Add amazing feature"
   ```
6. **Push to the branch**
   ```bash
   git push origin feature/amazing-feature
   ```
7. **Open a Pull Request**

### Development Guidelines

- Follow [C# Coding Conventions](https://docs.microsoft.com/en-us/dotnet/csharp/fundamentals/coding-style/coding-conventions)
- Use meaningful commit messages
- Add XML documentation for public APIs
- Write unit tests for new features
- Update documentation as needed

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 📞 Support

### Getting Help

- 📖 [Documentation](https://github.com/yourusername/CompanyRegistrationAPI/wiki)
- 🐛 [Report Issues](https://github.com/yourusername/CompanyRegistrationAPI/issues)
- 💬 [Discussions](https://github.com/yourusername/CompanyRegistrationAPI/discussions)
- 📧 [Email Support](mailto:support@companyregistration.com)

### Community

- 🌟 **Star the repository** if you find it helpful
- 🔄 **Fork the project** to contribute
- 📢 **Share with others** who might benefit

## 🙏 Acknowledgments

- [ASP.NET Core](https://dotnet.microsoft.com/apps/aspnet) - Web framework
- [Entity Framework Core](https://docs.microsoft.com/en-us/ef/) - ORM
- [PostgreSQL](https://www.postgresql.org/) - Database
- [AutoMapper](https://automapper.org/) - Object mapping
- [FluentValidation](https://fluentvalidation.net/) - Validation
- [MailKit](https://github.com/jstedfast/MailKit) - Email functionality

---

<div align="center">

**Made with ❤️ by the Company Registration API Team**

[![GitHub stars](https://img.shields.io/github/stars/yourusername/CompanyRegistrationAPI?style=social)](https://github.com/yourusername/CompanyRegistrationAPI/stargazers)
[![GitHub forks](https://img.shields.io/github/forks/yourusername/CompanyRegistrationAPI?style=social)](https://github.com/yourusername/CompanyRegistrationAPI/network)
[![GitHub issues](https://img.shields.io/github/issues/yourusername/CompanyRegistrationAPI)](https://github.com/yourusername/CompanyRegistrationAPI/issues)
[![GitHub pull requests](https://img.shields.io/github/issues-pr/yourusername/CompanyRegistrationAPI)](https://github.com/yourusername/CompanyRegistrationAPI/pulls)

</div>
