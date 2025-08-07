# Company Registration System

A modern, full-stack company registration system built with Angular 19 and ASP.NET Core Web API.

## Features

### Frontend (Angular 19)
- **Company Registration**: Complete sign-up form with required fields (Arabic/English names, email) and optional fields (phone, website)
- **Logo Upload**: File upload with preview functionality before submission
- **Separate Logo Upload**: Logo uploaded separately after company registration
- **OTP Validation**: Email verification with demo OTP shown in tooltip
- **Password Setup**: Secure password creation with strength validation (capital letter, special character, number, >6 chars)
- **User Authentication**: Login/logout functionality
- **Responsive Design**: Modern UI that works on all devices
- **Form Validation**: Real-time validation with error messages
- **Home Dashboard**: Displays company logo, "Hello {Company Name}", and logout button

### Backend (ASP.NET Core Web API)
- **Clean Architecture**: 4-layer architecture (Data, Repository, Services, API)
- **PostgreSQL Database**: Robust data storage
- **JWT Authentication**: Secure token-based authentication
- **File Management**: Separate logo upload and management endpoints
- **Email Service**: OTP delivery system
- **Input Validation**: Server-side validation and sanitization
- **Company Management**: Full CRUD operations for companies
- **Profile Management**: Company profile retrieval and management

## Technology Stack

### Frontend
- **Angular 19**: Latest version with standalone components
- **TypeScript**: Type-safe development
- **SCSS**: Advanced styling with modern CSS features
- **Reactive Forms**: Form handling and validation
- **HTTP Client**: API communication
- **Font Awesome**: Icons for UI elements

### Backend
- **ASP.NET Core 9**: Latest .NET framework
- **Entity Framework Core**: ORM for database operations
- **PostgreSQL**: Reliable database system
- **JWT Bearer Tokens**: Authentication mechanism
- **AutoMapper**: Object mapping
- **FluentValidation**: Input validation
- **Clean Architecture**: 4-layer design (Data, Repository, Services, API)

## Project Structure

```
company-registration-frontend/
├── src/
│   ├── app/
│   │   ├── components/
│   │   │   ├── sign-up/          # Company registration form with logo upload
│   │   │   ├── otp-validator/    # OTP verification with tooltip
│   │   │   ├── set-password/     # Password creation with validation
│   │   │   ├── login/           # User authentication
│   │   │   └── home/            # Dashboard with company info
│   │   ├── models/              # TypeScript interfaces
│   │   ├── services/            # API communication (Company, Auth, File, Profile)
│   │   └── app.routes.ts        # Application routing
│   └── assets/                  # Static files (default logo)
├── api-test.http               # API testing file
└── package.json
```

## Getting Started

### Prerequisites
- Node.js 18+ and npm
- Angular CLI 19+
- .NET 9 SDK
- PostgreSQL 12+
- VS Code REST Client extension (for API testing)

### Frontend Setup

1. **Install dependencies**:
   ```bash
   npm install
   ```

2. **Start development server**:
   ```bash
   npm start
   ```

3. **Build for production**:
   ```bash
   npm run build
   ```

4. **Access the application**:
   - Frontend: `http://localhost:4200`
   - Backend API: `http://localhost:5211/api`

### Backend Setup

1. **Navigate to backend directory**:
   ```bash
   cd ../company-registration-backend
   ```

2. **Restore packages**:
   ```bash
   dotnet restore
   ```

3. **Update database connection**:
   - Edit `appsettings.json` with your PostgreSQL connection string

4. **Run migrations**:
   ```bash
   dotnet ef database update
   ```

5. **Start the API**:
   ```bash
   dotnet run
   ```

**Note**: The API runs on `http://localhost:5211/api` by default.

## API Endpoints

### Company Endpoints
- `POST /api/Company/signup` - Register a new company (JSON payload)
- `GET /api/Company/by-email/{email}` - Check email availability
- `GET /api/Company/{id}` - Get company by ID
- `PUT /api/Company/{id}` - Update company
- `DELETE /api/Company/{id}` - Delete company
- `POST /api/Company/{id}/deactivate` - Deactivate company
- `POST /api/Company/{id}/activate` - Activate company
- `GET /api/Company/all` - Get all companies

### Authentication Endpoints
- `POST /api/Auth/send-otp` - Send OTP to company email (string payload)
- `POST /api/Auth/validate-otp` - Validate OTP (email + otpCode)
- `POST /api/Auth/set-password` - Set company password (email + otpCode + newPassword + confirmPassword)
- `POST /api/Auth/login` - Company login (email + password)
- `POST /api/Auth/logout` - Company logout (empty string payload)

### File Management Endpoints
- `POST /api/File/upload-logo/{companyId}` - Upload company logo
- `GET /api/File/logo/{companyId}` - Get company logo
- `DELETE /api/File/delete-logo/{companyId}` - Delete company logo
- `GET /api/File/logo-file/{fileName}` - Get logo file by name
- `GET /api/File/logo-image/{companyId}` - Get logo image

### Profile Endpoints
- `GET /api/Profile/company` - Get company profile
- `GET /api/Profile/me` - Get current user profile

## User Flow

1. **Sign Up**: User fills out company registration form with required fields (Arabic/English names, email, optional phone/website)
2. **Logo Upload**: Company logo is uploaded separately and can be previewed before submission
3. **Company Registration**: Company data is registered first using JSON payload, then logo is uploaded separately via File endpoint
4. **OTP Validation**: Email sent with OTP (string payload), user validates OTP using otpCode field (shown in tooltip for testing)
5. **Set Password**: User sets password with validation requirements (capital letter, special character, number, >6 chars) using newPassword field
6. **Login**: User logs in with email and password
7. **Home**: User sees company logo, "Hello {Company Name}", and logout option

## Security Features

- **Password Requirements**: Minimum 6 characters, capital letter, special character, number
- **Email Validation**: Unique email addresses only, required field
- **Phone Validation**: Optional field with valid phone number format
- **Website URL Validation**: Optional field with valid URL format
- **JWT Tokens**: Secure authentication
- **Input Sanitization**: XSS protection
- **CORS Configuration**: Cross-origin request handling
- **File Upload Validation**: Image type and size restrictions (max 5MB)
- **Separate Logo Upload**: Logo uploaded separately after company registration
- **API Contract Compliance**: Strict adherence to backend API specifications
- **Field Validation**: Server-side validation for all input fields

## Testing

### Demo Credentials
For testing purposes:
- **Demo OTP**: `123456` (shown in tooltip on OTP validation page)
- **Test Email**: Use any valid email format for testing
- **Test Password**: Must meet requirements (capital letter, special character, number, >6 chars)

### API Testing
Use the provided `api-test.http` file with VS Code REST Client extension to test all endpoints. The file includes:

- **Company Registration**: JSON payload with all required fields
- **OTP Operations**: Send OTP (string), Validate OTP (email + otpCode)
- **Password Setup**: Set password with validation (email + otpCode + newPassword + confirmPassword)
- **Authentication**: Login/logout operations
- **File Management**: Logo upload and retrieval
- **Profile Management**: Company profile operations

### User Flow Testing
1. Navigate to `http://localhost:4200`
2. Fill out the sign-up form with required fields
3. Upload and preview company logo
4. Submit registration
5. Use demo OTP `123456` for validation
6. Set password meeting all requirements
7. Login with email and password
8. View home page with company information

## Development Guidelines

### Code Quality
- Follow Angular style guide
- Use TypeScript strict mode
- Implement proper error handling
- Write unit tests for components
- Use reactive forms for all inputs
- Follow Clean Code methodology
- Implement 4-layer architecture (Data, Repository, Services, API)
- Ensure API contract compliance with backend specifications
- Use proper field naming conventions (otpCode, newPassword, etc.)

### Security Best Practices
- Validate all inputs on both client and server
- Use HTTPS in production
- Implement rate limiting
- Sanitize user data
- Use secure password hashing
- Validate email uniqueness
- Implement proper file upload security
- Use JWT tokens for authentication

## Deployment

### Frontend (Angular 16+)
- Build the application: `npm run build`
- Deploy to web server (Apache, Nginx, etc.)
- Configure reverse proxy for API calls
- Ensure CORS is properly configured

### Backend (.NET Core Web API)
- Publish the application: `dotnet publish`
- Deploy to IIS or cloud platform
- Configure environment variables
- Set up SSL certificates
- Configure PostgreSQL connection string
- Set up file storage for company logos

## Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests if applicable
5. Submit a pull request

## License

This project is licensed under the MIT License.

## Support

For support and questions, please contact the development team.

---

**Note**: This is a demo application for the "Sign Up As a Company" user story. For production use, implement additional security measures, proper error handling, and comprehensive testing. The system includes all required features: company registration, logo upload, OTP validation, password setup, login, and home dashboard.
