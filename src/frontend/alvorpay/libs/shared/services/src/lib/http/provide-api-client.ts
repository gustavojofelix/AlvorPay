import { HttpInterceptorFn, provideHttpClient, withInterceptors } from '@angular/common/http';
import { EnvironmentProviders } from '@angular/core';
import { apiErrorInterceptor } from './api-error.interceptor';
import { timeoutInterceptor } from './timeout.interceptor';

/**
 * The HTTP client of every AlvorPay application. All its failures are ApiErrors.
 * Angular adds the `X-XSRF-TOKEN` header that the API asks for with every change.
 */
export function provideApiClient(...interceptors: HttpInterceptorFn[]): EnvironmentProviders {
  return provideHttpClient(
    withInterceptors([apiErrorInterceptor, ...interceptors, timeoutInterceptor]),
  );
}
