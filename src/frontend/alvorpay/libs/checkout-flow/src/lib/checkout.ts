import { Injectable, computed, inject, linkedSignal, signal } from '@angular/core';
import { rxResource, toSignal } from '@angular/core/rxjs-interop';
import { ActivatedRoute } from '@angular/router';
import { firstValueFrom, map } from 'rxjs';
import { OPEN_STATUSES } from '@alvorpay/payments';
import { toApiError } from '@alvorpay/shared/services';
import { CheckoutGateway, PaymentRequest } from './checkout-gateway';
import { CheckoutSession } from './checkout-session';

/** The pages of a session, by their part of the address. */
export type CheckoutPage = '' | 'pending' | 'success' | 'failed';

/** `refused` is a definite no. After `unknown`, the payment may have started. */
export type PaymentProblem = 'method-unavailable' | 'refused' | 'unknown';

const UNAVAILABLE_METHOD_CODES = ['PAYMENT_METHOD_NOT_AVAILABLE', 'PAYMENT_METHOD_NOT_ENABLED'];
const DEFINITE_REFUSALS = ['forbidden', 'not-found', 'invalid', 'conflict', 'not-integrated'];

interface Attempt extends PaymentRequest {
  readonly sessionId: string;
  readonly idempotencyKey: string;
}

/** One checkout session, and the page that its payment calls for. Provided by the shell. */
@Injectable()
export class Checkout {
  private readonly gateway = inject(CheckoutGateway);
  private readonly sessionId = toSignal(
    inject(ActivatedRoute).params.pipe(map((params) => params['sessionId'] as string)),
    { requireSync: true },
  );
  private readonly loaded = rxResource({
    params: () => this.sessionId(),
    stream: ({ params }) => this.gateway.session(params),
  });
  /** Keeps the last known state when a later request fails. */
  readonly session = linkedSignal((): CheckoutSession | undefined =>
    this.loaded.hasValue() ? this.loaded.value() : undefined,
  );
  readonly error = this.loaded.error;

  private readonly sending = signal(false);
  readonly busy = this.sending.asReadonly();
  readonly problem = linkedSignal({
    source: this.sessionId,
    computation: (): PaymentProblem | null => null,
  });
  private attempt: Attempt | null = null;
  /** The failed payment that the customer has chosen to replace. */
  private readonly replaced = signal<string | null>(null);

  /** Comes from the server's answer only. The address must never decide what the customer is told. */
  readonly page = computed((): CheckoutPage => {
    const session = this.session();
    const payment = session?.payment;
    if (!session || !payment) {
      return '';
    }
    if (OPEN_STATUSES.includes(payment.status)) {
      return 'pending';
    }
    if (payment.status === 'SUCCEEDED') {
      return 'success';
    }
    return session.acceptsPayment && this.replaced() === payment.id ? '' : 'failed';
  });

  reload(): void {
    this.loaded.reload();
  }

  /** False when the server gave no answer. */
  async refresh(): Promise<boolean> {
    const sessionId = this.sessionId();
    try {
      this.accept(sessionId, await firstValueFrom(this.gateway.session(sessionId)));
      return true;
    } catch {
      return false;
    }
  }

  async pay(request: PaymentRequest): Promise<void> {
    if (this.sending()) {
      return;
    }
    const attempt = this.toAttempt(request);
    const previous = this.session()?.payment?.id;
    this.sending.set(true);
    this.problem.set(null);
    try {
      const session = await firstValueFrom(
        this.gateway.pay(attempt.sessionId, request, attempt.idempotencyKey),
      );
      this.accept(attempt.sessionId, session);
      this.attempt = null;
    } catch (error) {
      // The payment may exist although its answer was lost, so look before offering another try.
      await this.refresh();
      if (this.sessionId() !== attempt.sessionId) {
        return;
      }
      if (this.session()?.payment?.id === previous) {
        this.problem.set(toProblem(error));
      } else {
        this.attempt = null;
      }
    } finally {
      this.sending.set(false);
    }
  }

  /** Shows the form again after a failed payment. */
  tryAgain(): void {
    this.replaced.set(this.session()?.payment?.id ?? null);
  }

  /** The same request keeps its key, so that repeating it cannot charge the customer twice. */
  private toAttempt(request: PaymentRequest): Attempt {
    const sessionId = this.sessionId();
    const last = this.attempt;
    const repeated =
      last?.sessionId === sessionId &&
      last.method === request.method &&
      last.customerPhoneNumber === request.customerPhoneNumber;
    this.attempt = repeated ? last : { ...request, sessionId, idempotencyKey: crypto.randomUUID() };
    return this.attempt;
  }

  private accept(sessionId: string, session: CheckoutSession): void {
    if (this.sessionId() === sessionId) {
      this.session.set(session);
    }
  }
}

function toProblem(error: unknown): PaymentProblem {
  const { kind, code } = toApiError(error);
  if (code && UNAVAILABLE_METHOD_CODES.includes(code)) {
    return 'method-unavailable';
  }
  return DEFINITE_REFUSALS.includes(kind) ? 'refused' : 'unknown';
}
