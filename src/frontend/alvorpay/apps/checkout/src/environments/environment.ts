import { EnvironmentProviders, Provider } from '@angular/core';
import { provideUnavailableCheckout } from '@alvorpay/checkout-flow';
import { AppConfig } from '@alvorpay/shared/models';

/**
 * Production. Builds replace this file for development and testing (see project.json).
 * It must never import a `/demo` entry point: nobody may be shown a payment that did not happen.
 */
export const config: AppConfig = {
  environment: 'production',
  apiBaseUrl: '/api/v1',
  demonstration: false,
};

/** Checkout sessions do not exist in the backend yet. Replace this when they do. */
export const integrations: (Provider | EnvironmentProviders)[] = [provideUnavailableCheckout()];
