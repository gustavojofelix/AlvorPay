import { HttpInterceptorFn } from '@angular/common/http';
import { throwError, timeout } from 'rxjs';
import { ApiError } from '@alvorpay/shared/models';

const LONGEST_WAIT = 30_000;

/**
 * Stops waiting for a server that does not answer. The request may still have been carried out, so
 * nothing is repeated here: only a person, or an idempotency key, can make a repetition safe.
 */
export const timeoutInterceptor: HttpInterceptorFn = (request, next) =>
  next(request).pipe(
    timeout({ each: LONGEST_WAIT, with: () => throwError(() => new ApiError('unavailable')) }),
  );
