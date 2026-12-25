export type ApiErrorKind =
  | 'unauthorized'
  | 'forbidden'
  | 'not-found'
  | 'invalid'
  | 'conflict'
  | 'rate-limited'
  | 'offline'
  | 'unavailable'
  /** AlvorPay has no backend for this operation yet. */
  | 'not-integrated'
  | 'unexpected';

/** The only error that gateways let through, whatever transport they use. */
export class ApiError extends Error {
  constructor(
    readonly kind: ApiErrorKind,
    /** The stable `code` of the API, when it sent one. */
    readonly code: string | null = null,
    /** Quoted to support staff to find the request. */
    readonly traceId: string | null = null,
  ) {
    super(code ?? kind);
    this.name = 'ApiError';
  }
}
