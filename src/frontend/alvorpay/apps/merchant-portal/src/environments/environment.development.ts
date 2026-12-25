import { EnvironmentProviders, Provider } from '@angular/core';
import { Routes } from '@angular/router';
import { provideDemoAuthentication } from '@alvorpay/authentication/demo';
import { provideDemoPayments } from '@alvorpay/payments/demo';
import { AppConfig } from '@alvorpay/shared/models';

export const config: AppConfig = {
  environment: 'development',
  apiBaseUrl: '/api/v1',
  demonstration: true,
};

export const integrations: (Provider | EnvironmentProviders)[] = [
  provideDemoAuthentication({ delay: 400 }),
  provideDemoPayments({ delay: 400 }),
];

export const developmentRoutes: Routes = [
  {
    path: 'design-system',
    loadComponent: () => import('@alvorpay/design-system/gallery').then((file) => file.GalleryPage),
  },
];
