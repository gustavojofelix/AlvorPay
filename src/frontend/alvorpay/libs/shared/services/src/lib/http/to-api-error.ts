import { HttpErrorResponse } from '@angular/common/http';
import { ApiError, ApiErrorKind, ProblemDetails } from '@alvorpay/shared/models';

const KINDS: Readonly<Record<number, ApiErrorKind>> = {
  0: 'offline',
  400: 'invalid',
  401: 'unauthorized',
  403: 'forbidden',
  404: 'not-found',
  409: 'conflict',
  422: 'invalid',
  429: 'rate-limited',
};

/** Turns any failure into an ApiError. Server texts are dropped, because the interface has its own. */
export function toApiError(error: unknown): ApiError {
  if (error instanceof ApiError) {
    return error;
  }
  if (!(error instanceof HttpErrorResponse)) {
    return new ApiError('unexpected');
  }
  const problem = isProblem(error.error) ? error.error : {};
  const kind = KINDS[error.status] ?? (error.status >= 500 ? 'unavailable' : 'unexpected');
  return new ApiError(kind, problem.code ?? null, problem.traceId ?? null);
}

function isProblem(body: unknown): body is ProblemDetails {
  return typeof body === 'object' && body !== null && !(body instanceof ProgressEvent);
}
