import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  FormBuilder,
  FormGroup,
  Validators,
  ReactiveFormsModule,
} from '@angular/forms';
import { Router } from '@angular/router';
import { CompanyService } from '../../services/company.service';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './login.component.html',
  styleUrl: './login.component.scss',
})
export class LoginComponent implements OnInit {
  loginForm!: FormGroup;
  isLoading = false;
  errorMessage = '';
  showPassword = false;

  constructor(
    private fb: FormBuilder,
    private companyService: CompanyService,
    private authService: AuthService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.initForm();
    this.checkAuthStatus();
  }

  private initForm(): void {
    this.loginForm = this.fb.group({
      email: ['', [Validators.required, Validators.email]],
      password: ['', [Validators.required]],
    });
  }

  private checkAuthStatus(): void {
    if (this.authService.isAuthenticated()) {
      this.router.navigate(['/home']);
    }
  }

  togglePasswordVisibility(): void {
    this.showPassword = !this.showPassword;
  }

  async onSubmit(): Promise<void> {
    if (this.loginForm.valid) {
      this.isLoading = true;
      this.errorMessage = '';

      try {
        const loginData = {
          email: this.loginForm.value.email,
          password: this.loginForm.value.password,
        };

        const response = await this.companyService.login(loginData).toPromise();

        if (response && response.success) {
          // استخراج التوكن وبيانات الشركة من المكان الصحيح
          const token = response.data?.token;
          const companyData = {
            id: response.data?.companyId,
            email: response.data?.email,
            englishName: response.data?.companyName,
            arabicName: response.data?.companyArabicName,
            // أضف باقي الحقول حسب الحاجة
          };

          if (token) {
            // Store authentication data
            this.authService.setAuthData(token, companyData);
            // Navigate to home page
            this.router.navigate(['/home']);
          } else {
            this.errorMessage = 'Login failed. Token not received.';
          }
        } else {
          this.errorMessage = 'Login failed. Please try again.';
        }
      } catch (error: any) {
        this.errorMessage =
          error.error?.message ||
          'Login failed. Please check your credentials.';
      } finally {
        this.isLoading = false;
      }
    } else {
      this.markFormGroupTouched();
    }
  }

  private markFormGroupTouched(): void {
    Object.keys(this.loginForm.controls).forEach((key) => {
      const control = this.loginForm.get(key);
      control?.markAsTouched();
    });
  }

  getErrorMessage(controlName: string): string {
    const control = this.loginForm.get(controlName);
    if (control?.errors && control.touched) {
      if (control.errors['required']) {
        return `${controlName} is required`;
      }
      if (control.errors['email']) {
        return 'Please enter a valid email address';
      }
    }
    return '';
  }

  goToSignup(): void {
    this.router.navigate(['/signup']);
  }
}
