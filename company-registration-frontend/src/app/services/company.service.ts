import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';
import {
  Company,
  CompanyRegistrationRequest,
  OtpValidationRequest,
  SetPasswordRequest,
  LoginRequest,
  LoginResponse,
} from '../models/company.model';

@Injectable({
  providedIn: 'root',
})
export class CompanyService {
  public apiUrl = 'http://localhost:5211/api'; // Backend API URL

  constructor(private http: HttpClient) {}

  // Register a new company
  registerCompany(
    registrationData: CompanyRegistrationRequest
  ): Observable<any> {
    // Create JSON payload without logo file
    const payload = {
      arabicName: registrationData.arabicName,
      englishName: registrationData.englishName,
      email: registrationData.email,
      phoneNumber: registrationData.phoneNumber || '',
      websiteUrl: registrationData.websiteUrl || '',
    };

    return this.http.post(`${this.apiUrl}/Company/signup`, payload);
  }

  // Send OTP to company email
  // تم التعديل لإرسال الإيميل كـ string خام وليس object، لأن الباك اند يتوقع string فقط
  sendOtp(email: string): Observable<any> {
    return this.http.post(
      `${this.apiUrl}/Auth/send-otp`,
      JSON.stringify(email),
      {
        headers: { 'Content-Type': 'application/json' },
      }
    );
  }

  // Validate OTP
  validateOtp(otpData: OtpValidationRequest): Observable<any> {
    return this.http.post(`${this.apiUrl}/Auth/validate-otp`, otpData);
  }

  // Set password
  setPassword(passwordData: SetPasswordRequest): Observable<any> {
    return this.http.post(`${this.apiUrl}/Auth/set-password`, passwordData);
  }

  // Login company
  login(loginData: LoginRequest): Observable<LoginResponse> {
    return this.http.post<LoginResponse>(
      `${this.apiUrl}/Auth/login`,
      loginData
    );
  }

  // Helper to get auth headers
  private getAuthHeaders(): HttpHeaders {
    const token = localStorage.getItem('token');
    return token
      ? new HttpHeaders().set('Authorization', `Bearer ${token}`)
      : new HttpHeaders();
  }

  // Get company profile
  getCompanyProfile(): Observable<Company> {
    const headers = this.getAuthHeaders();
    return this.http.get<Company>(`${this.apiUrl}/Profile/company`, {
      headers,
    });
  }

  // Logout
  logout(): Observable<any> {
    const headers = this.getAuthHeaders();
    return this.http.post(`${this.apiUrl}/Auth/logout`, '', { headers });
  }

  // Check if email exists
  checkEmailExists(email: string): Observable<any> {
    return this.http.get(`${this.apiUrl}/Company/by-email/${email}`);
  }

  // Upload company logo
  uploadLogo(companyId: number, logoFile: File): Observable<any> {
    const formData = new FormData();
    formData.append('logoFile', logoFile);
    const headers = this.getAuthHeaders();
    return this.http.post(
      `${this.apiUrl}/File/upload-logo/${companyId}`,
      formData,
      { headers }
    );
  }

  // Get company logo
  getCompanyLogo(companyId: number): Observable<any> {
    const headers = this.getAuthHeaders();
    return this.http.get(`${this.apiUrl}/File/logo/${companyId}`, {
      headers,
      responseType: 'blob', // لتحميل الصورة كـ blob
    });
  }

  // Delete company logo
  deleteCompanyLogo(companyId: number): Observable<any> {
    const headers = this.getAuthHeaders();
    return this.http.delete(`${this.apiUrl}/File/delete-logo/${companyId}`, {
      headers,
    });
  }
}
