import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { CompanyService } from '../../services/company.service';
import { Company } from '../../models/company.model';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './home.component.html',
  styleUrl: './home.component.scss',
})
export class HomeComponent implements OnInit {
  company: Company | null = null;
  isLoading = true;
  errorMessage = '';

  constructor(
    private authService: AuthService,
    private companyService: CompanyService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.checkAuthStatus();
    this.loadCompanyProfile();
  }

  private checkAuthStatus(): void {
    if (!this.authService.isAuthenticated()) {
      this.router.navigate(['/login']);
      return;
    }

    // Get stored company data
    this.company = this.authService.getStoredCompany();
  }

  private loadCompanyProfile(): void {
    if (!this.authService.isAuthenticated()) {
      return;
    }

    this.companyService.getCompanyProfile().subscribe({
      next: (response: any) => {
        console.log('Company profile response:', response);

        // إذا كانت الاستجابة تحتوي على data
        if (response && response.data) {
          const companyData = {
            id: response.data.companyId,
            email: response.data.email,
            englishName: response.data.companyName || this.company?.englishName,
            arabicName:
              response.data.companyArabicName || this.company?.arabicName,
            phoneNumber: response.data.phoneNumber || this.company?.phoneNumber,
            websiteUrl: response.data.websiteUrl || this.company?.websiteUrl,
          };

          this.company = companyData;
          this.authService.updateCompanyData(companyData);
          console.log('Updated company data:', this.company);
        } else {
          // إذا كانت الاستجابة مباشرة
          this.company = response;
          this.authService.updateCompanyData(response);
        }

        this.isLoading = false;
      },
      error: (error: any) => {
        console.error('Error loading company profile:', error);
        this.errorMessage = 'Failed to load company profile.';
        this.isLoading = false;

        // If token is invalid, redirect to login
        if (error.status === 401) {
          this.authService.clearAuthData();
          this.router.navigate(['/login']);
        }
      },
    });
  }

  logout(): void {
    this.isLoading = true;

    this.companyService.logout().subscribe({
      next: () => {
        this.authService.clearAuthData();
        this.router.navigate(['/login']);
      },
      error: () => {
        // Even if logout API fails, clear local data and redirect
        this.authService.clearAuthData();
        this.router.navigate(['/login']);
      },
    });
  }

  getCompanyName(): string {
    return this.company?.englishName || this.company?.arabicName || 'Company';
  }

  getCompanyLogo(): string {
    if (this.company?.id) {
      // استخدم CompanyService لتحميل اللوجو
      this.companyService.getCompanyLogo(this.company.id).subscribe({
        next: (blob: Blob) => {
          const url = URL.createObjectURL(blob);
          const imgElement = document.querySelector(
            '.company-logo'
          ) as HTMLImageElement;
          if (imgElement) {
            imgElement.src = url;
          }
        },
        error: (error: any) => {
          console.error('Error loading logo:', error);
          // إذا فشل تحميل اللوجو، استخدم الصورة الافتراضية
          const imgElement = document.querySelector(
            '.company-logo'
          ) as HTMLImageElement;
          if (imgElement) {
            imgElement.src = 'assets/default-logo.png';
          }
        },
      });
      // إرجاع مسار مؤقت حتى يتم تحميل الصورة
      return 'assets/default-logo.png';
    }
    return 'assets/default-logo.png';
  }

  onImageError(event: any): void {
    const target = event.target as HTMLImageElement;
    if (target) {
      // منع الحلقة اللانهائية - إذا كان المسار الحالي هو default-logo.png، لا تحاول تحميله مرة أخرى
      if (target.src.includes('default-logo.png')) {
        // استخدم صورة افتراضية من base64 أو اترك الصورة فارغة
        target.src =
          'data:image/svg+xml;base64,PHN2ZyB3aWR0aD0iMTAwIiBoZWlnaHQ9IjEwMCIgdmlld0JveD0iMCAwIDEwMCAxMDAiIGZpbGw9Im5vbmUiIHhtbG5zPSJodHRwOi8vd3d3LnczLm9yZy8yMDAwL3N2ZyI+CjxyZWN0IHdpZHRoPSIxMDAiIGhlaWdodD0iMTAwIiBmaWxsPSIjRjNGNEY2Ii8+Cjx0ZXh0IHg9IjUwIiB5PSI1MCIgZm9udC1mYW1pbHk9IkFyaWFsIiBmb250LXNpemU9IjEyIiBmaWxsPSIjNjc3NDhCIiB0ZXh0LWFuY2hvcj0ibWlkZGxlIiBkeT0iLjNlbSI+TG9nbzwvdGV4dD4KPC9zdmc+';
        target.style.border = '1px solid #ddd';
        target.style.borderRadius = '4px';
      } else {
        // إذا كان المسار الحالي ليس default-logo.png، جرب تحميله
        target.src = 'assets/default-logo.png';
      }
    }
  }
}
