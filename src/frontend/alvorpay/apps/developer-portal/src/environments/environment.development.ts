import { EnvironmentProviders, Provider } from '@angular/core';
import { provideDemoApplications } from '@alvorpay/applications/demo';
import { provideDemoAuthentication } from '@alvorpay/authentication/demo';
import { provideDemoDeveloperTools } from '@alvorpay/developer-tools/demo';
import { AppConfig } from '@alvorpay/shared/models';
import { provideDemoWebhooks } from '@alvorpay/webhooks/demo';

export const config: AppConfig = {
  environment: 'development',
  apiBaseUrl: '/api/v1',
  demonstration: true,
};

export const integrations: (Provider | EnvironmentProviders)[] = [
  provideDemoAuthentication({ delay: 400 }),
  provideDemoApplications({ delay: 400 }),
  provideDemoDeveloperTools({ delay: 400 }),
  provideDemoWebhooks({ delay: 400 }),
];
