import { Injectable, computed, inject, linkedSignal, signal } from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import { SessionStore } from '@alvorpay/authentication';
import { PaymentReportsGateway, PaymentSummary, PaymentsGateway } from '@alvorpay/payments';
import { Clock } from '@alvorpay/shared/services';
import { lastDays } from '@alvorpay/shared/utilities';

const RECENT_PAYMENTS = 8;

/** What the dashboard shows. Provided by the page, so it ends with it. */
@Injectable()
export class DashboardStore {
  private readonly reports = inject(PaymentReportsGateway);
  private readonly payments = inject(PaymentsGateway);
  private readonly session = inject(SessionStore);
  private readonly merchantId = computed(() => this.session.merchant()?.id);

  readonly range = signal(lastDays(30, inject(Clock).today()));

  private readonly summaryResource = rxResource({
    params: () => {
      const merchantId = this.merchantId();
      return merchantId ? { merchantId, range: this.range() } : undefined;
    },
    stream: ({ params }) => this.reports.summarise(params.merchantId, params.range),
  });

  private readonly recentResource = rxResource({
    params: () => {
      const merchantId = this.merchantId();
      return merchantId ? { merchantId } : undefined;
    },
    stream: ({ params }) => this.payments.list({ ...params, limit: RECENT_PAYMENTS }),
  });

  /**
   * Keeps the last figures while a new period loads, so that the page does not jump.
   * It never keeps the figures of another merchant.
   */
  readonly summary = linkedSignal<PaymentSummary | null, PaymentSummary | null>({
    source: () => (this.summaryResource.hasValue() ? this.summaryResource.value() : null),
    computation: (loaded, previous) => {
      const kept = previous?.value ?? null;
      return loaded ?? (kept?.merchantId === this.merchantId() ? kept : null);
    },
  }).asReadonly();
  readonly summaryLoading = this.summaryResource.isLoading;
  readonly summaryError = this.summaryResource.error;

  readonly recent = computed(() =>
    this.recentResource.hasValue() ? this.recentResource.value().items : [],
  );
  readonly recentLoading = this.recentResource.isLoading;
  readonly recentError = this.recentResource.error;

  reloadSummary(): void {
    this.summaryResource.reload();
  }

  reloadRecent(): void {
    this.recentResource.reload();
  }
}
