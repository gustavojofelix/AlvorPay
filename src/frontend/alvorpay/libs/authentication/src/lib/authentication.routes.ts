import { Routes } from '@angular/router';
import { secondFactorGuard, signedOutGuard } from './guards';

const SHARED_ROUTES: Routes = [
  {
    path: 'second-factor',
    canActivate: [secondFactorGuard],
    loadComponent: () =>
      import('./second-factor/second-factor').then((file) => file.SecondFactorPage),
  },
  {
    // The links in emails are open to everyone, because someone who is signed in may follow one too.
    path: 'accept-invitation',
    data: { invitation: true },
    loadComponent: () =>
      import('./reset-password/reset-password').then((file) => file.ResetPasswordPage),
  },
  {
    path: 'verify-email',
    loadComponent: () => import('./verify-email/verify-email').then((file) => file.VerifyEmailPage),
  },
  {
    path: 'forgot-password',
    canActivate: [signedOutGuard],
    loadComponent: () =>
      import('./forgot-password/forgot-password').then((file) => file.ForgotPasswordPage),
  },
  {
    path: 'reset-password',
    loadComponent: () =>
      import('./reset-password/reset-password').then((file) => file.ResetPasswordPage),
  },
];

export const AUTHENTICATION_ROUTES: Routes = [
  {
    path: 'login',
    canActivate: [signedOutGuard],
    loadComponent: () => import('./login/login').then((file) => file.LoginPage),
  },
  {
    path: 'register',
    canActivate: [signedOutGuard],
    loadComponent: () => import('./register/register').then((file) => file.RegisterPage),
  },
  ...SHARED_ROUTES,
];

/** For Alvor staff, who cannot create their own account. */
export const STAFF_AUTHENTICATION_ROUTES: Routes = [
  {
    path: 'login',
    canActivate: [signedOutGuard],
    data: { staff: true },
    loadComponent: () => import('./login/login').then((file) => file.LoginPage),
  },
  ...SHARED_ROUTES,
];
