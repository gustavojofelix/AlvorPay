import { EnvironmentProviders, Provider } from '@angular/core';
import { Routes } from '@angular/router';
import { provideDemoApplications } from '@alvorpay/applications/demo';
import { provideDemoAuthentication } from '@alvorpay/authentication/demo';
import { provideDemoDeveloperTools } from '@alvorpay/developer-tools/demo';
import { provideDemoMerchant } from '@alvorpay/merchant/demo';
import { provideDemoPayments } from '@alvorpay/payments/demo';
import { AppConfig } from '@alvorpay/shared/models';
import { provideDemoWebhooks } from '@alvorpay/webhooks/demo';

export const config: AppConfig = {
  environment: 'testing',
  apiBaseUrl: '/api/v1',
  demonstration: true,
};

export const integrations: (Provider | EnvironmentProviders)[] = [
  provideDemoAuthentication({ delay: 0 }),
  provideDemoMerchant({ delay: 0 }),
  provideDemoPayments({ delay: 0 }),
  provideDemoApplications({ delay: 0 }),
  provideDemoDeveloperTools({ delay: 0 }),
  provideDemoWebhooks({ delay: 0 }),
];

export const developmentRoutes: Routes = [
  {
    path: 'design-system',
    loadComponent: () => import('@alvorpay/design-system/gallery').then((file) => file.GalleryPage),
  },
];
