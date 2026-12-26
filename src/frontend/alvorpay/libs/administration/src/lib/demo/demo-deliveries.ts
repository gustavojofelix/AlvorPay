import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiError, CursorPage } from '@alvorpay/shared/models';
import { DeliveriesGateway, DeliveryQuery } from '../deliveries/deliveries-gateway';
import {
  DeliveryAttempt,
  DeliveryStatus,
  MonitoredDelivery,
  MonitoredDeliveryDetails,
} from '../deliveries/webhook-delivery';
import { MonitoredPayment } from '../monitoring/monitored-payment';
import { DemoAdministration } from './demo-administration';
import { pageOf } from './demo-pages';

const EVENTS: Readonly<Record<string, string>> = {
  SUCCEEDED: 'payment.succeeded',
  FAILED: 'payment.failed',
  EXPIRED: 'payment.expired',
};
const DAYS = 3;
const ATTEMPTS_BEFORE_GIVING_UP = 10;

/** Sends nothing. The events are those of invented payments, and nobody received them. */
@Injectable()
export class DemoDeliveries implements DeliveriesGateway {
  private readonly administration = inject(DemoAdministration);
  private rows: readonly MonitoredDeliveryDetails[] | null = null;

  deliveries({
    cursor,
    limit,
    merchant,
    webhook,
    payment,
    status,
    event,
  }: DeliveryQuery): Observable<CursorPage<MonitoredDelivery>> {
    return this.administration.answer(() =>
      pageOf(
        this.all().filter(
          (row) =>
            (!cursor || row.id < cursor) &&
            (!merchant || row.merchant.id === merchant) &&
            (!webhook || row.webhookId === webhook) &&
            (!payment || row.paymentId === payment) &&
            (!status || row.status === status) &&
            (!event || row.eventType === event),
        ),
        limit,
      ),
    );
  }

  delivery(id: string): Observable<MonitoredDeliveryDetails> {
    return this.administration.answer(() => this.find(id));
  }

  retry(id: string): Observable<void> {
    return this.administration.answer(() => {
      const row = this.find(id);
      if (row.status !== 'DEAD') {
        throw new ApiError('conflict', 'DELIVERY_NOT_DEAD');
      }
      const sent: MonitoredDeliveryDetails = {
        ...row,
        status: 'PENDING',
        attemptCount: 0,
        nextAttemptAt: this.administration.now(),
        finishedAt: null,
      };
      this.rows = this.all().map((candidate) => (candidate.id === id ? sent : candidate));
      this.administration.record('webhook.sent-again', 'webhook-delivery', id, row.merchant);
    });
  }

  private find(id: string): MonitoredDeliveryDetails {
    const row = this.all().find((candidate) => candidate.id === id);
    if (!row) {
      throw new ApiError('not-found', 'DELIVERY_NOT_FOUND');
    }
    return row;
  }

  /** Newest first. */
  private all(): readonly MonitoredDeliveryDetails[] {
    this.rows ??= this.administration
      .recentPayments(DAYS)
      .filter(({ status }) => status in EVENTS)
      .map((payment, index) => this.describe(payment, index));
    return this.rows;
  }

  private describe(payment: MonitoredPayment, index: number): MonitoredDeliveryDetails {
    // A few that failed, to show what staff must look at.
    const status: DeliveryStatus =
      index % 40 === 5 ? 'DEAD' : index === 1 ? 'PENDING' : 'DELIVERED';
    const { name, status: merchantStatus } = this.administration.find(payment.merchantId);
    const startedAt = payment.updatedAt;
    const eventType = EVENTS[payment.status];
    const attempt = (number: number): DeliveryAttempt => ({
      id: `${payment.id}-attempt-${number}`,
      startedAt,
      durationMilliseconds: 120,
      responseStatus: status === 'DELIVERED' ? 200 : 503,
      responseBody: null,
      error: null,
    });
    const attemptCount = status === 'DEAD' ? ATTEMPTS_BEFORE_GIVING_UP : 1;
    return {
      id: `delivery-${payment.id}`,
      merchant: { id: payment.merchantId, name, status: merchantStatus },
      webhookId: `demo-webhook-${payment.merchantId}`,
      eventId: `event-${payment.id}`,
      eventType,
      paymentId: payment.id,
      refundId: null,
      status,
      attemptCount,
      createdAt: startedAt,
      nextAttemptAt: status === 'PENDING' ? this.administration.now() : null,
      finishedAt: status === 'PENDING' ? null : startedAt,
      url: 'https://loja.example/webhooks',
      payload: JSON.stringify({
        type: eventType,
        data: { id: payment.id, status: payment.status },
      }),
      attempts: Array.from({ length: attemptCount }, (_, number) => attempt(number + 1)),
    };
  }
}
