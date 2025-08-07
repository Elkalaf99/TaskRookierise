import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable } from 'rxjs';
import { Company } from '../models/company.model';

@Injectable({
  providedIn: 'root',
})
export class AuthService {
  private currentCompanySubject = new BehaviorSubject<Company | null>(null);
  public currentCompany$ = this.currentCompanySubject.asObservable();

  constructor() {
    this.loadStoredCompany();
  }

  // Store authentication data
  setAuthData(token: string, company: Company): void {
    localStorage.setItem('token', token);
    localStorage.setItem('company', JSON.stringify(company));
    this.currentCompanySubject.next(company);
  }

  // Get stored token
  getToken(): string | null {
    return localStorage.getItem('token');
  }

  // Get stored company
  getStoredCompany(): Company | null {
    const companyStr = localStorage.getItem('company');
    if (companyStr && companyStr !== 'undefined') {
      return JSON.parse(companyStr);
    }
    return null;
  }

  // Check if user is authenticated
  isAuthenticated(): boolean {
    return !!this.getToken();
  }

  // Clear authentication data
  clearAuthData(): void {
    localStorage.removeItem('token');
    localStorage.removeItem('company');
    this.currentCompanySubject.next(null);
  }

  // Load stored company on app initialization
  private loadStoredCompany(): void {
    const company = this.getStoredCompany();
    if (company) {
      this.currentCompanySubject.next(company);
    }
  }

  // Update current company data
  updateCompanyData(company: Company): void {
    localStorage.setItem('company', JSON.stringify(company));
    this.currentCompanySubject.next(company);
  }
}
