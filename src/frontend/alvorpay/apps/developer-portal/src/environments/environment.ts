import { EnvironmentProviders, Provider } from '@angular/core';
import { provideHttpApplications } from '@alvorpay/applications';
import { provideHttpAuthentication } from '@alvorpay/authentication';
import { provideHttpDeveloperTools } from '@alvorpay/developer-tools';
import { AppConfig } from '@alvorpay/shared/models';
import { provideHttpWebhooks } from '@alvorpay/webhooks';

/**
 * Every deployment, whether sandbox or production, uses this same build. The address is relative,
 * because each portal is served from the origin that also answers its `/api`.
 * It must never import a `/demo` entry point: a real page may not show invented data.
 */
export const config: AppConfig = {
  environment: 'production',
  apiBaseUrl: '/api/v1',
  demonstration: false,
};

export const integrations: (Provider | EnvironmentProviders)[] = [
  provideHttpApplications(),
  provideHttpAuthentication(),
  provideHttpDeveloperTools(),
  provideHttpWebhooks(),
];
