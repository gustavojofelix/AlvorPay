import { EnvironmentProviders, Provider } from '@angular/core';
import { provideDemoCheckout } from '@alvorpay/checkout-flow/demo';
import { AppConfig } from '@alvorpay/shared/models';

export const config: AppConfig = {
  environment: 'testing',
  apiBaseUrl: '/api/v1',
  demonstration: true,
};

export const integrations: (Provider | EnvironmentProviders)[] = [
  provideDemoCheckout({ delay: 0 }),
];
