import { InjectionToken } from '@angular/core';
import { AppConfig } from '@alvorpay/shared/models';

/** Each application provides it from its environment file. */
export const APP_CONFIG = new InjectionToken<AppConfig>('APP_CONFIG');
