import {
  HttpClient,
  HttpContext,
  HttpErrorResponse,
  HttpHeaders,
  HttpResponse,
} from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable, catchError, defer, map, of, throwError } from 'rxjs';
import { MerchantPath } from '@alvorpay/authentication';
import { Payment, toPayment } from '@alvorpay/payments';
import { CursorPageOfPaymentView } from '@alvorpay/shared/api-contract';
import { CursorPage } from '@alvorpay/shared/models';
import { Api, Clock, RAW_ERRORS, toApiError } from '@alvorpay/shared/services';
import { ApiExchange } from '../api-exchange';
import { PaymentDraft, SandboxGateway, SandboxPaymentQuery } from '../sandbox-gateway';

/** Those that say something to a developer. */
const SHOWN_HEADERS = ['Content-Type', 'Location', 'Idempotency-Replayed', 'Retry-After'];

/**
 * Shows the requests that really are sent, which are those of the portal: they need no API key,
 * because a key must never reach a browser. The answers have the format of `/api/v1/payments`.
 */
@Injectable()
export class HttpSandbox implements SandboxGateway {
  private readonly http = inject(HttpClient);
  private readonly api = inject(Api);
  private readonly merchant = inject(MerchantPath);
  private readonly clock = inject(Clock);

  createPayment(
    applicationId: string,
    draft: PaymentDraft,
    idempotencyKey: string,
  ): Observable<ApiExchange> {
    return this.exchange('POST', this.merchant.path('/test-payments'), {
      headers: { 'Content-Type': 'application/json', 'Idempotency-Key': idempotencyKey },
      body: JSON.stringify({ applicationId, ...draft }),
    });
  }

  readPayment(_applicationId: string, paymentId: string): Observable<ApiExchange> {
    return this.exchange(
      'GET',
      this.merchant.path(`/payments/${encodeURIComponent(paymentId)}`),
      {},
    );
  }

  payments(query: SandboxPaymentQuery): Observable<CursorPage<Payment>> {
    return this.api
      .get<CursorPageOfPaymentView>(this.merchant.path('/payments'), query)
      .pipe(map(({ items, nextCursor }) => ({ items: items.map(toPayment), nextCursor })));
  }

  private exchange(
    method: string,
    path: string,
    { headers = {}, body }: { headers?: Record<string, string>; body?: string },
  ): Observable<ApiExchange> {
    return defer(() => {
      const url = this.api.url(path);
      const start = this.clock.now().getTime();
      const toExchange = (answer: Answer): ApiExchange => ({
        id: `${start}`,
        at: new Date(start).toISOString(),
        method,
        path: url,
        requestHeaders: headers,
        requestBody: body ? maskPhoneNumber(body) : null,
        status: answer.status,
        responseHeaders: shown(answer.headers),
        responseBody: answer.body,
        durationMilliseconds: this.clock.now().getTime() - start,
        traceId: traceIdIn(answer.body),
      });
      return this.http
        .request(method, url, {
          headers,
          body,
          context: new HttpContext().set(RAW_ERRORS, true),
          observe: 'response',
          responseType: 'text',
        })
        .pipe(
          map((response: HttpResponse<string>) =>
            toExchange({
              status: response.status,
              headers: response.headers,
              body: response.body ?? '',
            }),
          ),
          catchError((error: unknown) =>
            // An answer such as 400 is what the developer wants to see. No answer is a failure.
            error instanceof HttpErrorResponse && error.status >= 400
              ? of(
                  toExchange({
                    status: error.status,
                    headers: error.headers,
                    body: typeof error.error === 'string' ? error.error : '',
                  }),
                )
              : throwError(() => toApiError(error)),
          ),
        );
    });
  }
}

interface Answer {
  readonly status: number;
  readonly headers: HttpHeaders;
  readonly body: string;
}

function shown(headers: HttpHeaders): Readonly<Record<string, string>> {
  return Object.fromEntries(
    SHOWN_HEADERS.flatMap((name) => {
      const value = headers.get(name);
      return value === null ? [] : [[name, value]];
    }),
  );
}

/** What is on the screen may be shared, so it hides the number as every answer of the API does. */
function maskPhoneNumber(body: string): string {
  return body.replace(/("customerPhoneNumber":")(\d+)(\d{3}")/, (_, start, hidden, end) =>
    [start, '*'.repeat(hidden.length), end].join(''),
  );
}

/** Only errors carry one. */
function traceIdIn(body: string): string | null {
  try {
    const { traceId } = JSON.parse(body) as { traceId?: unknown };
    return typeof traceId === 'string' ? traceId : null;
  } catch {
    return null;
  }
}
