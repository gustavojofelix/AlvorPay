/** One request to the API and its answer. Keys are left out, and phone numbers are masked. */
export interface ApiExchange {
  readonly id: string;
  readonly at: string;
  readonly method: string;
  /** With the query string. */
  readonly path: string;
  readonly requestHeaders: Readonly<Record<string, string>>;
  readonly requestBody: string | null;
  readonly status: number;
  readonly responseHeaders: Readonly<Record<string, string>>;
  readonly responseBody: string;
  readonly durationMilliseconds: number;
  /** Null when the answer named none. */
  readonly traceId: string | null;
}

export function isSuccess({ status }: ApiExchange): boolean {
  return status >= 200 && status < 300;
}
