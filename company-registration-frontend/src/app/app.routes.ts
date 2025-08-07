import { Routes } from '@angular/router';
import { SignUpComponent } from './components/sign-up/sign-up.component';
import { OtpValidatorComponent } from './components/otp-validator/otp-validator.component';
import { SetPasswordComponent } from './components/set-password/set-password.component';
import { LoginComponent } from './components/login/login.component';
import { HomeComponent } from './components/home/home.component';
import { LogoUploadComponent } from './components/logo-upload/logo-upload.component';

export const routes: Routes = [
  { path: '', redirectTo: '/signup', pathMatch: 'full' },
  { path: 'signup', component: SignUpComponent },
  { path: 'otp-validation', component: OtpValidatorComponent },
  { path: 'set-password', component: SetPasswordComponent },
  { path: 'login', component: LoginComponent },
  { path: 'home', component: HomeComponent },
  { path: '**', redirectTo: '/signup' }
];
