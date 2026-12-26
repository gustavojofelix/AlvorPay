import { Injectable, Provider, inject } from '@angular/core';
import { Observable, map } from 'rxjs';
import {
  CursorPageOfPaymentView,
  CursorPageOfRefundView,
  PaymentEventResponse,
  PaymentReportResponse,
  PaymentView,
  RefundView,
} from '@alvorpay/shared/api-contract';
import { CursorPage, DateRange } from '@alvorpay/shared/models';
import { Api } from '@alvorpay/shared/services';
import { knownValue } from '@alvorpay/shared/utilities';
import { PAYMENT_METHODS, PAYMENT_STATUSES, Payment, PaymentStatus } from '../payment';
import { PaymentDetails } from '../payment-details';
import { PaymentEvent } from '../payment-event';
import { PaymentReportsGateway } from '../payment-reports-gateway';
import { PaymentSummary } from '../payment-summary';
import { PaymentQuery, PaymentsGateway, RefundQuery, RefundRequest } from '../payments-gateway';
import { Refund } from '../refund';
import { toPayment, toPaymentDetails } from './to-payment';
import { toRefund } from './to-refund';

@Injectable()
class HttpPayments implements PaymentsGateway, PaymentReportsGateway {
  private readonly api = inject(Api);

  get(merchantId: string, id: string): Observable<PaymentDetails> {
    return this.api.get<PaymentView>(pathOf(merchantId, id)).pipe(map(toPaymentDetails));
  }

  list({ merchantId, ...query }: PaymentQuery): Observable<CursorPage<Payment>> {
    return this.api
      .get<CursorPageOfPaymentView>(`/portal/merchants/${merchantId}/payments`, query)
      .pipe(map(({ items, nextCursor }) => ({ items: items.map(toPayment), nextCursor })));
  }

  events(merchantId: string, id: string): Observable<readonly PaymentEvent[]> {
    return this.api.get<readonly PaymentEventResponse[]>(`${pathOf(merchantId, id)}/events`).pipe(
      map((events) =>
        events.map(({ status, source, reason, occurredAt }) => ({
          status: knownValue(PAYMENT_STATUSES, status),
          source,
          reason,
          occurredAt,
        })),
      ),
    );
  }

  cancel(merchantId: string, id: string): Observable<PaymentDetails> {
    return this.api
      .post<PaymentView>(`${pathOf(merchantId, id)}/cancellation`)
      .pipe(map(toPaymentDetails));
  }

  refundsOf(merchantId: string, paymentId: string): Observable<readonly Refund[]> {
    return this.api
      .get<readonly RefundView[]>(`${pathOf(merchantId, paymentId)}/refunds`)
      .pipe(map((refunds) => refunds.map(toRefund)));
  }

  refunds({ merchantId, ...query }: RefundQuery): Observable<CursorPage<Refund>> {
    return this.api
      .get<CursorPageOfRefundView>(`/portal/merchants/${merchantId}/refunds`, query)
      .pipe(map(({ items, nextCursor }) => ({ items: items.map(toRefund), nextCursor })));
  }

  refund(
    merchantId: string,
    paymentId: string,
    request: RefundRequest,
    idempotencyKey: string,
  ): Observable<Refund> {
    return this.api
      .post<RefundView>(`${pathOf(merchantId, paymentId)}/refunds`, request, idempotencyKey)
      .pipe(map(toRefund));
  }

  summarise(
    merchantId: string,
    range: DateRange,
    applicationId?: string,
  ): Observable<PaymentSummary> {
    return this.api
      .get<PaymentReportResponse>(`/portal/merchants/${merchantId}/reports/payments`, {
        ...range,
        applicationId,
      })
      .pipe(map(toSummary));
  }
}

function pathOf(merchantId: string, id: string): string {
  return `/portal/merchants/${merchantId}/payments/${encodeURIComponent(id)}`;
}

function toSummary({ counts, methods, ...report }: PaymentReportResponse): PaymentSummary {
  return {
    ...report,
    counts: Object.fromEntries(
      PAYMENT_STATUSES.map((status) => [status, counts[status] ?? 0]),
    ) as Record<PaymentStatus, number>,
    methods: methods.map((row) => ({ ...row, method: knownValue(PAYMENT_METHODS, row.method) })),
  };
}

export function provideHttpPayments(): Provider[] {
  return [
    HttpPayments,
    { provide: PaymentsGateway, useExisting: HttpPayments },
    { provide: PaymentReportsGateway, useExisting: HttpPayments },
  ];
}
