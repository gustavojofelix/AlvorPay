import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { tap } from 'rxjs';
import { APP_CONFIG, toApiError } from '@alvorpay/shared/services';
import { SessionStore } from './session-store';

/** A wrong password or code also answers 401. It says nothing about the session. */
const WRONG_ANSWERS: readonly (string | null)[] = ['SIGN_IN_FAILED', 'CODE_INVALID'];

/**
 * Sends the session cookie to the AlvorPay API and to nobody else.
 * A 401 ends the session here too. A 403 does not: the page explains it.
 */
export const sessionInterceptor: HttpInterceptorFn = (request, next) => {
  const { apiBaseUrl } = inject(APP_CONFIG);
  if (!request.url.startsWith(`${apiBaseUrl}/`)) {
    return next(request);
  }
  const session = inject(SessionStore);
  const router = inject(Router);
  return next(request.clone({ withCredentials: true })).pipe(
    tap({
      error: (error: unknown) => {
        if (
          error instanceof HttpErrorResponse &&
          error.status === 401 &&
          session.signedIn() &&
          !WRONG_ANSWERS.includes(toApiError(error).code)
        ) {
          const returnUrl = router.url;
          session.clear();
          void router.navigate(['/login'], { queryParams: { returnUrl } });
        }
      },
    }),
  );
};
