/** The error format of the AlvorPay API (RFC 9457). See docs/api/api-conventions.md. */
export interface ProblemDetails {
  readonly title?: string;
  readonly status?: number;
  readonly code?: string;
  readonly traceId?: string;
  readonly errors?: Readonly<Record<string, readonly string[]>>;
}
