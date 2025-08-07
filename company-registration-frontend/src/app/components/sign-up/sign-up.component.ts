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
import { CompanyRegistrationRequest } from '../../models/company.model';

@Component({
  selector: 'app-sign-up',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './sign-up.component.html',
  styleUrl: './sign-up.component.scss',
})
export class SignUpComponent implements OnInit {
  signUpForm!: FormGroup;
  logoFile: File | null = null;
  logoPreview: string | null = null;
  isLoading = false;
  errorMessage = '';
  successMessage = '';

  constructor(
    private fb: FormBuilder,
    private companyService: CompanyService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.initForm();
  }

  private initForm(): void {
    this.signUpForm = this.fb.group({
      arabicName: ['', [Validators.required, Validators.minLength(2)]],
      englishName: ['', [Validators.required, Validators.minLength(2)]],
      email: ['', [Validators.required, Validators.email]],
      phoneNumber: ['', [Validators.pattern(/^[\+]?[1-9][\d]{0,15}$/)]],
      websiteUrl: ['', [Validators.pattern(/^https?:\/\/.+/)]],
    });
  }

  onLogoSelected(event: any): void {
    const file = event.target.files[0];
    if (file) {
      // Validate file type
      if (!file.type.startsWith('image/')) {
        this.errorMessage = 'Please select a valid image file';
        return;
      }

      // Validate file size (max 5MB)
      if (file.size > 5 * 1024 * 1024) {
        this.errorMessage = 'Logo file size should be less than 5MB';
        return;
      }

      this.logoFile = file;
      this.logoPreview = URL.createObjectURL(file);
      this.errorMessage = '';
    }
  }

  removeLogo(): void {
    this.logoFile = null;
    this.logoPreview = null;
    const fileInput = document.getElementById('logoInput') as HTMLInputElement;
    if (fileInput) {
      fileInput.value = '';
    }
  }

  async onSubmit(): Promise<void> {
    if (this.signUpForm.valid) {
      this.isLoading = true;
      this.errorMessage = '';
      this.successMessage = '';

      try {
        // First, register the company without logo
        const formData: CompanyRegistrationRequest = {
          ...this.signUpForm.value,
          logoFile: undefined, // Don't include logo in initial registration
        };

        const response = await this.companyService
          .registerCompany(formData)
          .toPromise();

        // If logo is selected, upload it separately after successful registration
        if (this.logoFile && response?.id) {
          try {
            await this.companyService
              .uploadLogo(response.id, this.logoFile)
              .toPromise();
            console.log('Logo uploaded successfully');
          } catch (logoError: any) {
            console.warn('Logo upload failed:', logoError);
            // Continue with registration even if logo upload fails
          }
        }

        this.successMessage =
          'Registration successful! Please check your email for OTP.';

        // Store email for OTP validation
        localStorage.setItem('pendingEmail', formData.email);

        // Navigate to OTP validation after a short delay
        setTimeout(() => {
          this.router.navigate(['/otp-validation']);
        }, 2000);
      } catch (error: any) {
        this.errorMessage =
          error.error?.message || 'Registration failed. Please try again.';
      } finally {
        this.isLoading = false;
      }
    } else {
      this.markFormGroupTouched();
    }
  }

  private markFormGroupTouched(): void {
    Object.keys(this.signUpForm.controls).forEach((key) => {
      const control = this.signUpForm.get(key);
      control?.markAsTouched();
    });
  }

  getErrorMessage(controlName: string): string {
    const control = this.signUpForm.get(controlName);
    if (control?.errors && control.touched) {
      if (control.errors['required']) {
        return `${controlName} is required`;
      }
      if (control.errors['email']) {
        return 'Please enter a valid email address';
      }
      if (control.errors['minlength']) {
        return `${controlName} must be at least ${control.errors['minlength'].requiredLength} characters`;
      }
      if (control.errors['pattern']) {
        if (controlName === 'phoneNumber') {
          return 'Please enter a valid phone number';
        }
        if (controlName === 'websiteUrl') {
          return 'Please enter a valid website URL (starting with http:// or https://)';
        }
      }
    }
    return '';
  }

  goToLogin(): void {
    this.router.navigate(['/login']);
  }
}
