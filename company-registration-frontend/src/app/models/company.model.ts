export interface Company {
  id?: number;
  arabicName: string;
  englishName: string;
  email: string;
  phoneNumber?: string;
  websiteUrl?: string;
  logoUrl?: string;
  password?: string;
  isActive?: boolean;
  createdAt?: Date;
  updatedAt?: Date;
}

export interface CompanyRegistrationRequest {
  arabicName: string;
  englishName: string;
  email: string;
  phoneNumber?: string;
  websiteUrl?: string;
  logoFile?: File;
}

export interface OtpValidationRequest {
  email: string;
  otpCode: string; // Changed from 'otp' to 'otpCode' to match API
}

export interface SetPasswordRequest {
  email: string;
  otpCode: string; // Changed from 'otp' to 'otpCode' to match API
  newPassword: string; // Changed from 'password' to 'newPassword' to match API
  confirmPassword: string;
}

export interface LoginRequest {
  email: string;
  password: string;
}

export interface LoginResponse {
  success: boolean;
  message: string;
  data: {
    token: string;
    expiresInMinutes: number;
    userId: number;
    companyId: number;
    email: string;
    companyName: string;
    companyArabicName: string;
    tokenType: string;
  };
  errors: string[];
}

export interface SendOtpRequest {
  email: string;
}

export interface LogoutRequest {
  // Empty body or simple string as shown in API
}
