import { EnvironmentProviders, Provider } from '@angular/core';
import { provideDemoAdministration } from '@alvorpay/administration/demo';
import { provideDemoAuthentication } from '@alvorpay/authentication/demo';
import { AppConfig } from '@alvorpay/shared/models';

export const config: AppConfig = {
  environment: 'testing',
  apiBaseUrl: '/api/v1',
  demonstration: true,
};

export const integrations: (Provider | EnvironmentProviders)[] = [
  provideDemoAuthentication({ delay: 0, staff: true }),
  provideDemoAdministration({ delay: 0 }),
];
