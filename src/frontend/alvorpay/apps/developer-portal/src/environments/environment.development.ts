import { EnvironmentProviders, Provider } from '@angular/core';
import { provideHttpApplications } from '@alvorpay/applications';
import { provideHttpAuthentication } from '@alvorpay/authentication';
import { provideHttpDeveloperTools } from '@alvorpay/developer-tools';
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
  provideHttpWebhooks(),
];
