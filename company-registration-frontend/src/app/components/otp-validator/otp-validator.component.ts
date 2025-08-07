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

@Component({
  selector: 'app-otp-validator',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './otp-validator.component.html',
  styleUrl: './otp-validator.component.scss',
})
export class OtpValidatorComponent implements OnInit {
  otpForm!: FormGroup;
  email: string = '';
  isLoading = false;
  errorMessage = '';
  successMessage = '';
  showOtpTooltip = false;
  demoOtp = '123456'; // Demo OTP for testing

  constructor(
    private fb: FormBuilder,
    private companyService: CompanyService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.initForm();
    this.loadEmail();
  }

  private initForm(): void {
    this.otpForm = this.fb.group({
      otpCode: ['', [Validators.required, Validators.pattern(/^\d{6}$/)]],
    });
  }

  private loadEmail(): void {
    this.email = localStorage.getItem('pendingEmail') || '';
    if (!this.email) {
      this.router.navigate(['/signup']);
    }
  }

  showOtpHint(): void {
    this.showOtpTooltip = true;
    setTimeout(() => {
      this.showOtpTooltip = false;
    }, 3000);
  }

  async onSubmit(): Promise<void> {
    if (this.otpForm.valid) {
      this.isLoading = true;
      this.errorMessage = '';
      this.successMessage = '';

      try {
        const otpData = {
          email: this.email,
          otpCode: this.otpForm.value.otpCode,
        };

        const response = await this.companyService
          .validateOtp(otpData)
          .toPromise();

        this.successMessage =
          'OTP validated successfully! Redirecting to set password...';

        // حفظ كود OTP في localStorage لاستخدامه في تعيين كلمة المرور
        localStorage.setItem('pendingOtp', this.otpForm.value.otpCode);

        // Navigate to set password page after a short delay
        setTimeout(() => {
          this.router.navigate(['/set-password']);
        }, 2000);
      } catch (error: any) {
        this.errorMessage =
          error.error?.message || 'Invalid OTP. Please try again.';
      } finally {
        this.isLoading = false;
      }
    } else {
      this.markFormGroupTouched();
    }
  }

  private markFormGroupTouched(): void {
    Object.keys(this.otpForm.controls).forEach((key) => {
      const control = this.otpForm.get(key);
      control?.markAsTouched();
    });
  }

  getErrorMessage(controlName: string): string {
    const control = this.otpForm.get(controlName);
    if (control?.errors && control.touched) {
      if (control.errors['required']) {
        return 'OTP is required';
      }
      if (control.errors['pattern']) {
        return 'OTP must be 6 digits';
      }
    }
    return '';
  }

  resendOtp(): void {
    // امسح كود OTP القديم عند إعادة الإرسال
    localStorage.removeItem('pendingOtp');
    this.isLoading = true;
    this.errorMessage = '';

    this.companyService.sendOtp(this.email).subscribe({
      next: () => {
        this.successMessage =
          'OTP resent successfully! Please check your email.';
        this.isLoading = false;
      },
      error: (error: any) => {
        this.errorMessage =
          error.error?.message || 'Failed to resend OTP. Please try again.';
        this.isLoading = false;
      },
    });
  }

  goBackToSignup(): void {
    this.router.navigate(['/signup']);
  }
}
