import { EnvironmentProviders, Provider } from '@angular/core';
import { Routes } from '@angular/router';
import { provideHttpApplications } from '@alvorpay/applications';
import { provideHttpAuthentication } from '@alvorpay/authentication';
import { provideHttpDeveloperTools } from '@alvorpay/developer-tools';
import { provideHttpMerchant } from '@alvorpay/merchant';
import { provideHttpPayments } from '@alvorpay/payments';
import { AppConfig } from '@alvorpay/shared/models';
import { provideHttpWebhooks } from '@alvorpay/webhooks';

/**
 * The dev server sends `/api` to a backend on this computer (see proxy.conf.mjs), so the pages show
 * its real data. The `testing` configuration is the one with invented data.
 */
export const config: AppConfig = {
  environment: 'development',
  apiBaseUrl: '/api/v1',
  demonstration: false,
};

export const integrations: (Provider | EnvironmentProviders)[] = [
  provideHttpApplications(),
  provideHttpAuthentication(),
  provideHttpDeveloperTools(),
  provideHttpMerchant(),
  provideHttpPayments(),
  provideHttpWebhooks(),
];

export const developmentRoutes: Routes = [
  {
    path: 'design-system',
    loadComponent: () => import('@alvorpay/design-system/gallery').then((file) => file.GalleryPage),
  },
];
