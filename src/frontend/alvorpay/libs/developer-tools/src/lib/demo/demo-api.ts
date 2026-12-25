import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { Payment, toPayment } from '@alvorpay/payments';
import { ApiError, CursorPage } from '@alvorpay/shared/models';
import { Clock } from '@alvorpay/shared/services';
import { ApiExchange } from '../api-exchange';
import { RequestLogQuery, RequestLogsGateway } from '../request-logs-gateway';
import { PaymentDraft, SandboxGateway, SandboxPaymentQuery } from '../sandbox-gateway';
import { SCENARIOS } from '../sandbox/scenarios';
import { injectDemoAnswer } from './demo-answer';
import { DemoPayment, mask, validate, viewOf } from './demo-payment';

const MINUTE = 60_000;
/** The simulated provider of the backend offers only these. */
const AVAILABLE_METHODS = ['MPESA', 'EMOLA'];

interface State {
  /** Both newest first. */
  payments: readonly DemoPayment[];
  log: readonly ApiExchange[];
  readonly usedKeys: Map<string, { readonly request: string; readonly answer: string }>;
}

interface Answer {
  readonly status: number;
  readonly body: string;
  readonly headers?: Readonly<Record<string, string>>;
}

/**
 * Imitates the payment endpoints in memory, with the rules and errors of docs/api/api-conventions.md.
 * The sandbox and the log share it, so every test request also appears in the log.
 */
@Injectable()
export class DemoApi implements SandboxGateway, RequestLogsGateway {
  private readonly clock = inject(Clock);
  private readonly answer = injectDemoAnswer();
  private readonly states = new Map<string, State>();

  createPayment(
    applicationId: string,
    draft: PaymentDraft,
    idempotencyKey: string,
  ): Observable<ApiExchange> {
    return this.answer(() =>
      this.create(this.stateOf(applicationId), draft, idempotencyKey, this.clock.now().getTime()),
    );
  }

  readPayment(applicationId: string, paymentId: string): Observable<ApiExchange> {
    return this.answer(() =>
      this.read(this.stateOf(applicationId), paymentId, this.clock.now().getTime()),
    );
  }

  payments({ applicationId, cursor, limit }: SandboxPaymentQuery): Observable<CursorPage<Payment>> {
    return this.answer(() => {
      const now = this.clock.now().getTime();
      const { items, nextCursor } = pageOf(this.stateOf(applicationId).payments, limit, cursor);
      return { items: items.map((payment) => toPayment(viewOf(payment, now))), nextCursor };
    });
  }

  list({
    applicationId,
    cursor,
    limit,
    errorsOnly,
  }: RequestLogQuery): Observable<CursorPage<ApiExchange>> {
    return this.answer(() =>
      pageOf(
        this.stateOf(applicationId).log.filter(({ status }) => !errorsOnly || status >= 400),
        limit,
        cursor,
      ),
    );
  }

  get(applicationId: string, id: string): Observable<ApiExchange> {
    return this.answer(() => {
      const exchange = this.stateOf(applicationId).log.find((candidate) => candidate.id === id);
      if (!exchange) {
        throw new ApiError('not-found');
      }
      return exchange;
    });
  }

  private create(state: State, draft: PaymentDraft, key: string, now: number): ApiExchange {
    const request = JSON.stringify(draft);
    return this.record(state, now, {
      method: 'POST',
      path: '/api/v1/payments',
      requestHeaders: { 'Content-Type': 'application/json', 'Idempotency-Key': key },
      requestBody: JSON.stringify({
        ...draft,
        customerPhoneNumber: mask(draft.customerPhoneNumber),
      }),
      answer: (traceId) => {
        const errors = validate(draft, key);
        if (errors) {
          return problem(400, 'VALIDATION_FAILED', 'The request is invalid.', traceId, errors);
        }
        const used = state.usedKeys.get(key);
        if (used) {
          return used.request === request
            ? { status: 201, body: used.answer, headers: { 'Idempotency-Replayed': 'true' } }
            : problem(
                422,
                'IDEMPOTENCY_KEY_REUSED',
                'This idempotency key was already used with a different request.',
                traceId,
              );
        }
        if (!AVAILABLE_METHODS.includes(draft.method)) {
          return problem(
            422,
            'PAYMENT_METHOD_NOT_AVAILABLE',
            'This payment method is not available.',
            traceId,
          );
        }
        const payment = { id: demoId(now, state.payments.length), draft, createdAt: now };
        const answer = JSON.stringify(viewOf(payment, now));
        state.payments = [payment, ...state.payments];
        state.usedKeys.set(key, { request, answer });
        return {
          status: 201,
          body: answer,
          headers: { Location: `/api/v1/payments/${payment.id}` },
        };
      },
    });
  }

  private read(state: State, id: string, now: number): ApiExchange {
    return this.record(state, now, {
      method: 'GET',
      path: `/api/v1/payments/${id}`,
      requestHeaders: {},
      requestBody: null,
      answer: (traceId) => {
        const payment = state.payments.find((candidate) => candidate.id === id);
        return payment
          ? { status: 200, body: JSON.stringify(viewOf(payment, now)) }
          : problem(404, 'PAYMENT_NOT_FOUND', 'The payment does not exist.', traceId);
      },
    });
  }

  private record(
    state: State,
    now: number,
    request: Pick<ApiExchange, 'method' | 'path' | 'requestHeaders' | 'requestBody'> & {
      readonly answer: (traceId: string) => Answer;
    },
  ): ApiExchange {
    const number = state.log.length;
    const id = demoId(now, number);
    const traceId = `${id.replaceAll('-', '').slice(0, 24)}${String(number).padStart(8, '0')}`;
    const { answer, ...rest } = request;
    const { status, body, headers } = answer(traceId);
    const exchange: ApiExchange = {
      ...rest,
      id,
      at: new Date(now).toISOString(),
      requestHeaders: { Authorization: 'Bearer ***', ...rest.requestHeaders },
      status,
      responseHeaders: {
        'Content-Type': status >= 400 ? 'application/problem+json' : 'application/json',
        ...headers,
      },
      responseBody: body,
      durationMilliseconds: 18 + ((number * 41) % 90),
      traceId,
    };
    state.log = [exchange, ...state.log];
    return exchange;
  }

  /** The first application of a merchant has a history. The others start without one. */
  private stateOf(applicationId: string): State {
    let state = this.states.get(applicationId);
    if (!state) {
      state = { payments: [], log: [], usedKeys: new Map() };
      this.states.set(applicationId, state);
      if (applicationId.endsWith('1')) {
        this.fill(state);
      }
    }
    return state;
  }

  /** Ends before today began, so that identifiers and addresses stay the same all day. */
  private fill(state: State): void {
    const today = Date.parse(`${this.clock.today()}T00:00:00+02:00`);
    const digits = Object.values(SCENARIOS);
    for (let age = 26; age > 0; age--) {
      const at = today - age * 113 * MINUTE;
      const draft: PaymentDraft = {
        merchantReference: `ORDER-${1040 - age}`,
        amount: age % 11 === 5 ? 0 : 5_000 + ((age * 7_350) % 90_000),
        currency: 'MZN',
        method: age % 9 === 4 ? 'VISA' : age % 3 === 0 ? 'EMOLA' : 'MPESA',
        customerPhoneNumber: `258${age % 3 === 0 ? '86' : '84'}1234${digits[age % 7] ?? '000'}`,
      };
      this.create(state, draft, `order-${1040 - age}`, at);
      const newest = state.payments[0];
      if (newest?.createdAt === at && age % 2 === 0) {
        this.read(state, newest.id, at + MINUTE);
      }
    }
  }
}

function problem(
  status: number,
  code: string,
  title: string,
  traceId: string,
  errors?: Readonly<Record<string, readonly string[]>>,
): Answer {
  return { status, body: JSON.stringify({ title, status, code, traceId, errors }) };
}

function pageOf<T extends { readonly id: string }>(
  all: readonly T[],
  limit: number,
  cursor: string | undefined,
): CursorPage<T> {
  const found = all.filter(({ id }) => !cursor || id < cursor);
  const items = found.slice(0, limit);
  return { items, nextCursor: found.length > limit ? items[items.length - 1].id : null };
}

/** Begins with the creation time, like the identifiers of the API, so sorting by ID sorts by age. */
function demoId(time: number, tail: number): string {
  const digits = time.toString(16).padStart(12, '0');
  return `${digits.slice(0, 8)}-${digits.slice(8)}-7000-8000-${String(tail).padStart(12, '0')}`;
}
