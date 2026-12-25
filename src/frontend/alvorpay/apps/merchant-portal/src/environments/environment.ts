import { EnvironmentProviders, Provider } from '@angular/core';
import { Routes } from '@angular/router';
import { provideUnavailableApplications } from '@alvorpay/applications';
import { provideUnavailableAuthentication } from '@alvorpay/authentication';
import { provideUnavailableDeveloperTools } from '@alvorpay/developer-tools';
import { provideUnavailablePayments } from '@alvorpay/payments';
import { AppConfig } from '@alvorpay/shared/models';
import { provideUnavailableWebhooks } from '@alvorpay/webhooks';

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
  provideUnavailablePayments(),
  provideUnavailableApplications(),
  provideUnavailableDeveloperTools(),
  provideUnavailableWebhooks(),
];

export const developmentRoutes: Routes = [];
