# TaskRookierise

A comprehensive company registration system with Angular frontend and ASP.NET Core backend.

## Project Structure

```
TaskRookierise/
├── company-registration-frontend/    # Angular Frontend
└── CompanyRegistrationAPI/           # ASP.NET Core Backend
```

## Features

### Frontend (Angular)

- Company registration and signup
- User authentication and login
- OTP validation
- Password setup
- Logo upload functionality
- Responsive design with modern UI

### Backend (ASP.NET Core)

- RESTful API endpoints
- JWT authentication
- Email service for OTP
- File upload handling
- Entity Framework Core with SQL Server
- AutoMapper for DTO mapping
- FluentValidation for input validation

## Technology Stack

### Frontend

- Angular 17+
- TypeScript
- SCSS for styling
- Font Awesome icons

### Backend

- ASP.NET Core 9.0
- Entity Framework Core
- SQL Server
- JWT Bearer Authentication
- AutoMapper
- FluentValidation
- MailKit for email services

## Getting Started

### Prerequisites

- .NET 9.0 SDK
- Node.js 18+ and npm
- SQL Server (or SQL Server Express)
- Git

### Backend Setup

1. Navigate to the backend directory:

   ```bash
   cd CompanyRegistrationAPI
   ```

2. Update the connection string in `appsettings.json`:

   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=your_server;Database=TaskRookierise;Trusted_Connection=true;TrustServerCertificate=true;"
   }
   ```

3. Run Entity Framework migrations:

   ```bash
   dotnet ef database update
   ```

4. Run the API:
   ```bash
   dotnet run
   ```

The API will be available at `https://localhost:7001` (or the configured port).

### Frontend Setup

1. Navigate to the frontend directory:

   ```bash
   cd company-registration-frontend
   ```

2. Install dependencies:

   ```bash
   npm install
   ```

3. Update the API base URL in the services if needed.

4. Run the development server:
   ```bash
   ng serve
   ```

The application will be available at `http://localhost:4200`.

## API Endpoints

### Authentication

- `POST /api/auth/login` - User login
- `POST /api/auth/signup` - Company registration
- `POST /api/auth/validate-otp` - OTP validation
- `POST /api/auth/set-password` - Set user password

### Company Management

- `GET /api/company/profile` - Get company profile
- `PUT /api/company/profile` - Update company profile
- `POST /api/company/upload-logo` - Upload company logo

### File Management

- `POST /api/file/upload` - Upload files
- `GET /api/file/{filename}` - Download files

## Environment Configuration

### Backend Environment Variables

- `JwtSettings:SecretKey` - JWT secret key
- `JwtSettings:Issuer` - JWT issuer
- `JwtSettings:Audience` - JWT audience
- `EmailSettings:Host` - SMTP host
- `EmailSettings:Port` - SMTP port
- `EmailSettings:Username` - SMTP username
- `EmailSettings:Password` - SMTP password

### Frontend Configuration

Update the API base URL in the services to match your backend URL.

## Database Schema

The application uses Entity Framework Core with the following main entities:

- `User` - User accounts and authentication
- `Company` - Company information
- `CompanyLogo` - Company logo files
- `OTP` - One-time password records

## Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests if applicable
5. Submit a pull request

## License

This project is licensed under the MIT License.

## Support

For support and questions, please open an issue in the GitHub repository.
