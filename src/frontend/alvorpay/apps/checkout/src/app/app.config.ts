import { ApplicationConfig, provideBrowserGlobalErrorListeners } from '@angular/core';
import { provideRouter } from '@angular/router';
import { APP_CONFIG, provideApiClient } from '@alvorpay/shared/services';
import { config, integrations } from '../environments/environment';
import { appRoutes } from './app.routes';

export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideRouter(appRoutes),
    provideApiClient(),
    { provide: APP_CONFIG, useValue: config },
    integrations,
  ],
};
