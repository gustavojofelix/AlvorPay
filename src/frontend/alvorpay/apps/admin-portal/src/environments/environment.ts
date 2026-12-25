import { EnvironmentProviders, Provider } from '@angular/core';
import { provideUnavailableAdministration } from '@alvorpay/administration';
import { provideUnavailableAuthentication } from '@alvorpay/authentication';
import { AppConfig } from '@alvorpay/shared/models';

/**
 * Production. Builds replace this file for development and testing (see project.json).
 * It must never import a `/demo` entry point: a production page may not show invented figures.
 */
export const config: AppConfig = {
  environment: 'production',
  apiBaseUrl: '/api/v1',
  demonstration: false,
};

/** Backends that do not exist yet are reported as unavailable. Replace each one when it is built. */
export const integrations: (Provider | EnvironmentProviders)[] = [
  provideUnavailableAuthentication(),
  provideUnavailableAdministration(),
];
