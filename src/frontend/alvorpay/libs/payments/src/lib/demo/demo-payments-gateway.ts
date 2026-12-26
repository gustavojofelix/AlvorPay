import { Injectable, InjectionToken, inject } from '@angular/core';
import { Observable, defer, delay, of } from 'rxjs';
import { BUSINESS_TIME_ZONE, DEFAULT_CURRENCY } from '@alvorpay/shared/constants';
import { ApiError, CursorPage, DateRange } from '@alvorpay/shared/models';
import { Clock } from '@alvorpay/shared/services';
import { addDays, dayInZone, daysIn, previousRange } from '@alvorpay/shared/utilities';
import { toPayment } from '../api/to-payment';
import {
  OPEN_STATUSES,
  PAYMENT_METHODS,
  PAYMENT_STATUSES,
  Payment,
  PaymentStatus,
} from '../payment';
import { PaymentDetails } from '../payment-details';
import { PaymentEvent } from '../payment-event';
import { PaymentReportsGateway } from '../payment-reports-gateway';
import { PaymentSummary } from '../payment-summary';
import { PaymentQuery, PaymentsGateway } from '../payments-gateway';
import { Refund } from '../refund';
import { demoPaymentsOn, demoTimeOf } from './demo-payments';

const DAYS_OF_HISTORY = 400;

/** How long each demo answer takes, to make loading states visible. Zero in tests. */
export const DEMO_DELAY = new InjectionToken<number>('DEMO_DELAY');

/** Lists and totals come from the same invented payments, so the figures on a page always agree. */
@Injectable()
export class DemoPaymentsGateway implements PaymentsGateway, PaymentReportsGateway {
  private readonly clock = inject(Clock);
  private readonly delay = inject(DEMO_DELAY);

  get(merchantId: string, id: string): Observable<PaymentDetails> {
    return this.answer(() => this.find(merchantId, id));
  }

  events(merchantId: string, id: string): Observable<readonly PaymentEvent[]> {
    return this.answer(() => {
      const { status, createdAt, updatedAt, failureReason } = this.find(merchantId, id);
      const created: PaymentEvent = {
        status: 'CREATED',
        source: 'API',
        reason: null,
        occurredAt: createdAt,
      };
      const latest = { status, source: 'CALLBACK', reason: failureReason, occurredAt: updatedAt };
      return status === 'CREATED' ? [created] : [created, latest];
    });
  }

  /** The demonstration changes nothing, so nothing can be stopped or given back. */
  cancel(): Observable<never> {
    return this.refuse();
  }

  refund(): Observable<never> {
    return this.refuse();
  }

  refundsOf(): Observable<readonly Refund[]> {
    return this.answer(() => []);
  }

  refunds(): Observable<CursorPage<Refund>> {
    return this.answer(() => ({ items: [], nextCursor: null }));
  }

  list(query: PaymentQuery): Observable<CursorPage<Payment>> {
    return this.answer(() => {
      const found: Payment[] = [];
      const today = this.clock.today();
      for (let age = 0; age < DAYS_OF_HISTORY && found.length <= query.limit; age++) {
        const newestFirst = this.paymentsOn(query.merchantId, addDays(today, -age)).reverse();
        found.push(
          ...newestFirst.filter(
            (payment) =>
              (!query.cursor || payment.id < query.cursor) &&
              (!query.merchantReference || payment.merchantReference === query.merchantReference) &&
              (!query.status || payment.status === query.status) &&
              (!query.method || payment.method === query.method) &&
              isWithin(payment, query),
          ),
        );
      }
      const items = found.slice(0, query.limit);
      return { items, nextCursor: found.length > query.limit ? items[items.length - 1].id : null };
    });
  }

  summarise(merchantId: string, range: DateRange): Observable<PaymentSummary> {
    return this.answer(() => {
      const days = daysIn(range).map((day) => ({
        day,
        payments: this.paymentsOn(merchantId, day),
      }));
      const all = days.flatMap(({ payments }) => payments);
      const count = (status: PaymentStatus) => all.filter((p) => p.status === status).length;
      return {
        merchantId,
        range,
        ...totals(all),
        previouslyCollected: totals(
          daysIn(previousRange(range)).flatMap((day) => this.paymentsOn(merchantId, day)),
        ).collected,
        refunded: { amount: 0, currency: DEFAULT_CURRENCY },
        counts: Object.fromEntries(
          PAYMENT_STATUSES.map((status) => [status, count(status)]),
        ) as Record<PaymentStatus, number>,
        daily: days.map(({ day, payments }) => ({ day, ...totals(payments) })),
        methods: PAYMENT_METHODS.map((method) => ({
          method,
          ...totals(all.filter((payment) => payment.method === method)),
        })),
      };
    });
  }

  private find(merchantId: string, id: string): PaymentDetails {
    const createdAt = demoTimeOf(id);
    const payment =
      createdAt &&
      this.paymentsOn(merchantId, dayInZone(createdAt, BUSINESS_TIME_ZONE)).find(
        (candidate) => candidate.id === id,
      );
    if (!payment) {
      throw new ApiError('not-found');
    }
    return {
      ...payment,
      description: null,
      customerName: null,
      customerEmail: null,
      expiresAt: null,
      settlementStatus:
        payment.status === 'SUCCEEDED' || OPEN_STATUSES.includes(payment.status)
          ? 'AWAITING'
          : 'NOT_DUE',
      refunded: { amount: 0, currency: payment.amount.currency },
      cancelRequestedAt: null,
    };
  }

  private refuse(): Observable<never> {
    return this.answer(() => {
      throw new ApiError('not-integrated');
    });
  }

  private paymentsOn(merchantId: string, day: string): Payment[] {
    return demoPaymentsOn(merchantId, day, this.clock.now()).map(toPayment);
  }

  private answer<T>(create: () => T): Observable<T> {
    const answer = defer(() => of(create()));
    return this.delay > 0 ? answer.pipe(delay(this.delay)) : answer;
  }
}

function isWithin({ createdAt }: Payment, { from, to }: PaymentQuery): boolean {
  const day = dayInZone(new Date(createdAt), BUSINESS_TIME_ZONE);
  return (!from || day >= from) && (!to || day <= to);
}

function totals(payments: readonly Payment[]) {
  const succeeded = payments.filter((payment) => payment.status === 'SUCCEEDED');
  return {
    succeeded: succeeded.length,
    collected: {
      amount: succeeded.reduce((sum, payment) => sum + payment.amount.amount, 0),
      currency: DEFAULT_CURRENCY,
    },
  };
}
