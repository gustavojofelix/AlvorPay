import { Injectable, InjectionToken, inject } from '@angular/core';
import { Observable, defer, delay, of, throwError } from 'rxjs';
import { ApiError } from '@alvorpay/shared/models';
import { Clock } from '@alvorpay/shared/services';
import { CheckoutGateway, PaymentRequest } from '../checkout-gateway';
import { CheckoutPayment, CheckoutSession } from '../checkout-session';
import { demoSessions } from './demo-sessions';

export const DEMO_CHECKOUT_DELAY = new InjectionToken<number>('DEMO_CHECKOUT_DELAY');

type Result = Pick<CheckoutPayment, 'status' | 'failureReason'>;

/** By the last digits of the phone number, as in `MockPaymentProvider`. Any others succeed. */
const RESULTS: Readonly<Record<string, Result>> = {
  '001': { status: 'FAILED', failureReason: 'INSUFFICIENT_FUNDS' },
  '005': { status: 'PROCESSING', failureReason: null },
  '007': { status: 'EXPIRED', failureReason: null },
};
const LOST_ANSWER = '003';

/** Moves a payment one step each time its session is read. Reloading the page forgets it. */
@Injectable()
export class DemoCheckout implements CheckoutGateway {
  private readonly clock = inject(Clock);
  private readonly delay = inject(DEMO_CHECKOUT_DELAY);
  private readonly sessions = new Map(
    demoSessions(this.clock.now().toISOString()).map((session) => [session.id, session]),
  );
  private readonly results = new Map<string, Result>();
  private readonly paymentsByKey = new Map<string, string>();

  session(sessionId: string): Observable<CheckoutSession> {
    return this.answer(() => {
      const session = this.find(sessionId);
      const next = this.advance(session);
      this.sessions.set(sessionId, next);
      return next;
    });
  }

  pay(sessionId: string, request: PaymentRequest, key: string): Observable<CheckoutSession> {
    return this.answer(() => {
      const session = this.find(sessionId);
      if (this.paymentsByKey.has(key)) {
        return session;
      }
      if (!session.acceptsPayment) {
        throw new ApiError('conflict');
      }
      const ending = request.customerPhoneNumber.slice(-3);
      const id = `demo-payment-${this.paymentsByKey.size + 1}`;
      this.paymentsByKey.set(key, id);
      this.results.set(id, RESULTS[ending] ?? { status: 'SUCCEEDED', failureReason: null });
      const started: CheckoutSession = {
        ...session,
        acceptsPayment: false,
        payment: {
          id,
          method: request.method,
          status: 'PENDING',
          failureReason: null,
          updatedAt: this.clock.now().toISOString(),
        },
      };
      this.sessions.set(sessionId, started);
      if (ending === LOST_ANSWER) {
        throw new ApiError('offline');
      }
      return started;
    });
  }

  private advance(session: CheckoutSession): CheckoutSession {
    const { payment } = session;
    const result = payment && this.results.get(payment.id);
    if (!result || (payment.status !== 'PENDING' && payment.status !== 'PROCESSING')) {
      return session;
    }
    const next: Result =
      payment.status === 'PENDING' ? { status: 'PROCESSING', failureReason: null } : result;
    return {
      ...session,
      acceptsPayment: next.status === 'FAILED' || next.status === 'EXPIRED',
      payment: { ...payment, ...next, updatedAt: this.clock.now().toISOString() },
    };
  }

  private find(sessionId: string): CheckoutSession {
    const session = this.sessions.get(sessionId);
    if (!session) {
      throw new ApiError('not-found');
    }
    return session;
  }

  private answer(work: () => CheckoutSession): Observable<CheckoutSession> {
    return defer(() => {
      try {
        return of(work());
      } catch (error) {
        return throwError(() => error);
      }
    }).pipe(delay(this.delay));
  }
}
