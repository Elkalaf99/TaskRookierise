import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  FormBuilder,
  FormGroup,
  Validators,
  ReactiveFormsModule,
  AbstractControl,
} from '@angular/forms';
import { Router } from '@angular/router';
import { CompanyService } from '../../services/company.service';

@Component({
  selector: 'app-set-password',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './set-password.component.html',
  styleUrl: './set-password.component.scss',
})
export class SetPasswordComponent implements OnInit {
  passwordForm!: FormGroup;
  email: string = '';
  isLoading = false;
  errorMessage = '';
  successMessage = '';
  showPassword = false;
  showConfirmPassword = false;

  constructor(
    private fb: FormBuilder,
    private companyService: CompanyService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.initForm();
    this.loadEmail();
    // منع الوصول إذا لم يوجد إيميل
    if (!localStorage.getItem('pendingEmail')) {
      this.router.navigate(['/signup']);
    }
  }

  private initForm(): void {
    this.passwordForm = this.fb.group(
      {
        password: [
          '',
          [
            Validators.required,
            Validators.minLength(6),
            this.passwordStrengthValidator,
          ],
        ],
        confirmPassword: ['', [Validators.required]],
      },
      { validators: this.passwordMatchValidator }
    );
  }

  private loadEmail(): void {
    this.email = localStorage.getItem('pendingEmail') || '';
    if (!this.email) {
      this.router.navigate(['/signup']);
    }
  }

  // Custom password strength validator
  private passwordStrengthValidator(
    control: AbstractControl
  ): { [key: string]: boolean } | null {
    const password = control.value;
    if (!password) return null;

    const hasCapital = /[A-Z]/.test(password);
    const hasSpecial = /[!@#$%^&*(),.?":{}|<>]/.test(password);
    const hasNumber = /\d/.test(password);

    if (!hasCapital || !hasSpecial || !hasNumber) {
      return { passwordStrength: true };
    }

    return null;
  }

  // Custom password match validator
  private passwordMatchValidator(
    control: AbstractControl
  ): { [key: string]: boolean } | null {
    const password = control.get('password');
    const confirmPassword = control.get('confirmPassword');

    if (
      password &&
      confirmPassword &&
      password.value !== confirmPassword.value
    ) {
      return { passwordMismatch: true };
    }

    return null;
  }

  togglePasswordVisibility(): void {
    this.showPassword = !this.showPassword;
  }

  toggleConfirmPasswordVisibility(): void {
    this.showConfirmPassword = !this.showConfirmPassword;
  }

  getPasswordStrength(): {
    strength: string;
    color: string;
    percentage: number;
  } {
    const password = this.passwordForm.get('password')?.value || '';

    if (!password) {
      return { strength: '', color: '', percentage: 0 };
    }

    let score = 0;
    const hasCapital = /[A-Z]/.test(password);
    const hasSpecial = /[!@#$%^&*(),.?":{}|<>]/.test(password);
    const hasNumber = /\d/.test(password);
    const hasMinLength = password.length >= 6;

    if (hasCapital) score += 25;
    if (hasSpecial) score += 25;
    if (hasNumber) score += 25;
    if (hasMinLength) score += 25;

    if (score <= 25) {
      return { strength: 'Weak', color: '#e53e3e', percentage: score };
    } else if (score <= 50) {
      return { strength: 'Fair', color: '#dd6b20', percentage: score };
    } else if (score <= 75) {
      return { strength: 'Good', color: '#d69e2e', percentage: score };
    } else {
      return { strength: 'Strong', color: '#38a169', percentage: score };
    }
  }

  async onSubmit(): Promise<void> {
    if (this.passwordForm.valid) {
      const email = localStorage.getItem('pendingEmail');
      const otpCode = localStorage.getItem('pendingOtp');
      if (!email) {
        this.errorMessage =
          'Email not found. Please start the process from signup.';
        return;
      }
      if (!otpCode) {
        this.errorMessage =
          'OTP verification required. Please validate your OTP.';
        this.router.navigate(['/otp-validation']);
        return;
      }
      this.isLoading = true;
      this.errorMessage = '';
      this.successMessage = '';
      try {
        const passwordData = {
          email: email,
          otpCode: otpCode,
          newPassword: this.passwordForm.value.password,
          confirmPassword: this.passwordForm.value.confirmPassword,
        };
        const response = await this.companyService
          .setPassword(passwordData)
          .toPromise();
        this.successMessage =
          'Password set successfully! Redirecting to login...';
        // Clear pending data
        localStorage.removeItem('pendingEmail');
        localStorage.removeItem('pendingOtp');
        // Navigate to login after a short delay
        setTimeout(() => {
          this.router.navigate(['/login']);
        }, 2000);
      } catch (error: any) {
        this.errorMessage =
          error.error?.message || 'Failed to set password. Please try again.';
      } finally {
        this.isLoading = false;
      }
    } else {
      this.markFormGroupTouched();
    }
  }

  private markFormGroupTouched(): void {
    Object.keys(this.passwordForm.controls).forEach((key) => {
      const control = this.passwordForm.get(key);
      control?.markAsTouched();
    });
  }

  getErrorMessage(controlName: string): string {
    const control = this.passwordForm.get(controlName);
    if (control?.errors && control.touched) {
      if (control.errors['required']) {
        return `${controlName === 'otpCode' ? 'OTP' : controlName} is required`;
      }
      if (control.errors['minlength']) {
        return `${controlName} must be at least ${control.errors['minlength'].requiredLength} characters`;
      }
      if (control.errors['pattern']) {
        if (controlName === 'otpCode') {
          return 'OTP must be 6 digits';
        }
      }
      if (control.errors['passwordStrength']) {
        return 'Password must contain at least one capital letter, special character, and number';
      }
    }

    // Check form-level errors
    const formErrors = this.passwordForm.errors;
    if (
      formErrors &&
      formErrors['passwordMismatch'] &&
      controlName === 'confirmPassword'
    ) {
      return 'Passwords do not match';
    }

    return '';
  }

  goBackToOtp(): void {
    this.router.navigate(['/otp-validation']);
  }

  // Helper methods for password requirements
  hasCapitalLetter(): boolean {
    const password = this.passwordForm.get('password')?.value || '';
    return /[A-Z]/.test(password);
  }

  hasSpecialCharacter(): boolean {
    const password = this.passwordForm.get('password')?.value || '';
    return /[!@#$%^&*(),.?":{}|<>]/.test(password);
  }

  hasNumber(): boolean {
    const password = this.passwordForm.get('password')?.value || '';
    return /\d/.test(password);
  }
}
