import { EnvironmentProviders, Provider } from '@angular/core';
import { provideHttpAdministration } from '@alvorpay/administration';
import { provideHttpAuthentication } from '@alvorpay/authentication';
import { AppConfig } from '@alvorpay/shared/models';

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
  provideHttpAdministration(),
  provideHttpAuthentication(),
];
