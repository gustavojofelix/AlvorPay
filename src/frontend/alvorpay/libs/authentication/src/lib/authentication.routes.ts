import { Routes } from '@angular/router';
import { signedOutGuard } from './guards';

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
  {
    path: 'forgot-password',
    canActivate: [signedOutGuard],
    loadComponent: () =>
      import('./forgot-password/forgot-password').then((file) => file.ForgotPasswordPage),
  },
  {
    // Open to everyone: someone who is signed in may also follow a recovery link.
    path: 'reset-password',
    loadComponent: () =>
      import('./reset-password/reset-password').then((file) => file.ResetPasswordPage),
  },
];
