import { HttpInterceptorFn } from '@angular/common/http';
import { catchError, throwError } from 'rxjs';
import { RAW_ERRORS } from './raw-errors';
import { toApiError } from './to-api-error';

/** Must come first, so that it sees errors after every other interceptor. */
export const apiErrorInterceptor: HttpInterceptorFn = (request, next) =>
  next(request).pipe(
    catchError((error: unknown) =>
      throwError(() => (request.context.get(RAW_ERRORS) ? error : toApiError(error))),
    ),
  );
