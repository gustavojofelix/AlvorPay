import { HttpInterceptorFn, provideHttpClient, withInterceptors } from '@angular/common/http';
import { EnvironmentProviders } from '@angular/core';
import { apiErrorInterceptor } from './api-error.interceptor';

/** The HTTP client of every AlvorPay application. All its failures are ApiErrors. */
export function provideApiClient(...interceptors: HttpInterceptorFn[]): EnvironmentProviders {
  return provideHttpClient(withInterceptors([apiErrorInterceptor, ...interceptors]));
}
