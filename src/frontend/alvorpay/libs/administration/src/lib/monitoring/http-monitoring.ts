import { Injectable, inject } from '@angular/core';
import { Observable, map } from 'rxjs';
import { PAYMENT_STATUSES, toPayment, toPaymentDetails, toRefund } from '@alvorpay/payments';
import {
  CursorPageOfMonitoredPayment,
  CursorPageOfOpenReviewResponse,
  MonitoredPaymentDetails as DetailsDto,
  MonitoredPayment as PaymentDto,
} from '@alvorpay/shared/api-contract';
import { CursorPage } from '@alvorpay/shared/models';
import { Api, PageRequest } from '@alvorpay/shared/services';
import { knownValue } from '@alvorpay/shared/utilities';
import { toPage } from '../common/to-page';
import { MonitoredPayment, MonitoredPaymentDetails, OpenReview } from './monitored-payment';
import { MonitoringGateway, MonitoringQuery } from './monitoring-gateway';

@Injectable()
export class HttpMonitoring implements MonitoringGateway {
  private readonly api = inject(Api);

  payments({
    merchant,
    reference,
    ...query
  }: MonitoringQuery): Observable<CursorPage<MonitoredPayment>> {
    return this.api
      .get<CursorPageOfMonitoredPayment>('/admin/payments', {
        merchantId: merchant,
        merchantReference: reference,
        ...query,
      })
      .pipe(map(toPage(toMonitoredPayment)));
  }

  payment(id: string): Observable<MonitoredPaymentDetails> {
    return this.api
      .get<DetailsDto>(`/admin/payments/${encodeURIComponent(id)}`)
      .pipe(map(toDetails));
  }

  openReviews(query: PageRequest): Observable<CursorPage<OpenReview>> {
    return this.api
      .get<CursorPageOfOpenReviewResponse>('/admin/reviews', query)
      .pipe(
        map(
          toPage(({ payment, ...review }) => ({ ...review, payment: toMonitoredPayment(payment) })),
        ),
      );
  }

  closeReview(reviewId: string, resolution: string): Observable<void> {
    return this.api.post(`/admin/reviews/${encodeURIComponent(reviewId)}/closing`, { resolution });
  }
}

function toMonitoredPayment(dto: PaymentDto): MonitoredPayment {
  return { ...toPayment(dto), merchantId: dto.merchantId, merchantName: dto.merchantName };
}

function toDetails(dto: DetailsDto): MonitoredPaymentDetails {
  return {
    ...toPaymentDetails(dto),
    merchantId: dto.merchantId,
    merchantName: dto.merchantName ?? dto.merchantId,
    provider: dto.provider,
    reviews: dto.reviews,
    events: dto.events.map(({ status, source, reason, occurredAt }) => ({
      status: knownValue(PAYMENT_STATUSES, status),
      source,
      reason,
      occurredAt,
    })),
    refunds: dto.refunds.map(toRefund),
  };
}
