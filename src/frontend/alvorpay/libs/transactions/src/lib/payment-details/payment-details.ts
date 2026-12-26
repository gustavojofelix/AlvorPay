import {
  ChangeDetectionStrategy,
  Component,
  computed,
  effect,
  inject,
  input,
  linkedSignal,
} from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { SessionStore } from '@alvorpay/authentication';
import {
  Alert,
  Button,
  Card,
  ConfirmDialog,
  Skeleton,
  Toaster,
  Tone,
} from '@alvorpay/design-system/components';
import { PageContainer, PageHeader } from '@alvorpay/design-system/layouts';
import {
  OPEN_STATUSES,
  PaymentFacts,
  PaymentStatusBadge,
  PaymentsGateway,
} from '@alvorpay/payments';
import { Formatter, I18n, usePageTitle } from '@alvorpay/shared/services';
import { Action, ErrorState } from '@alvorpay/shared/ui';
import { PaymentHistory } from '../payment-history/payment-history';
import { PaymentRefunds } from '../payment-refunds/payment-refunds';
import { PAYMENT_DETAILS_TEXTS } from './texts';

/** How often an open payment is read again while its page is visible. */
const CHECK_INTERVAL = 5_000;

@Component({
  selector: 'tx-payment-details-page',
  imports: [
    Alert,
    Button,
    Card,
    ConfirmDialog,
    ErrorState,
    PageContainer,
    PageHeader,
    PaymentFacts,
    PaymentHistory,
    PaymentRefunds,
    PaymentStatusBadge,
    RouterLink,
    Skeleton,
  ],
  templateUrl: './payment-details.html',
  styleUrl: './payment-details.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PaymentDetailsPage {
  /** From the address. */
  readonly id = input.required<string>();

  private readonly gateway = inject(PaymentsGateway);
  private readonly toaster = inject(Toaster);
  private readonly session = inject(SessionStore);
  private readonly merchantId = computed(() => this.session.merchant()?.id);
  protected readonly format = inject(Formatter);
  protected readonly text = inject(I18n).texts(PAYMENT_DETAILS_TEXTS);

  protected readonly resource = rxResource({
    params: () => {
      const merchantId = this.merchantId();
      return merchantId ? { merchantId, id: this.id() } : undefined;
    },
    stream: ({ params }) => this.gateway.get(params.merchantId, params.id),
  });
  protected readonly payment = computed(() =>
    this.resource.hasValue() ? this.resource.value() : null,
  );
  protected readonly heading = computed(
    () => this.payment()?.merchantReference ?? this.text().title,
  );
  protected readonly breadcrumbs = computed(() => [
    { label: this.text().transactions, link: '/transactions' },
    { label: this.heading() },
  ]);

  protected readonly canCancel = computed(() => {
    const payment = this.payment();
    return (
      !!payment &&
      OPEN_STATUSES.includes(payment.status) &&
      !payment.cancelRequestedAt &&
      this.session.can('payments:write')
    );
  });
  protected readonly canStillChange = computed(() => {
    const payment = this.payment();
    return !!payment && OPEN_STATUSES.includes(payment.status);
  });
  protected readonly canSeeRefunds = computed(() => this.session.can('refunds:read'));
  /** Belongs to one payment, and must not outlive it. */
  protected readonly cancelling = linkedSignal({
    source: () => `${this.merchantId()}/${this.id()}`,
    computation: () => false,
  });
  protected readonly cancellation = new Action(() => `${this.merchantId()}/${this.id()}`);

  /** What the status means for the merchant. */
  protected readonly explanation = computed<{ tone: Tone; sentences: readonly string[] } | null>(
    () => {
      const payment = this.payment();
      if (!payment) {
        return null;
      }
      const text = this.text();
      const meaning = text.statuses[payment.status];
      if (OPEN_STATUSES.includes(payment.status)) {
        return { tone: 'warning', sentences: [meaning, text.doNotChargeAgain] };
      }
      return {
        tone: payment.status === 'SUCCEEDED' ? 'success' : 'neutral',
        sentences: payment.failureReason
          ? [this.describeFailure(payment.failureReason), meaning]
          : [meaning],
      };
    },
  );

  constructor() {
    usePageTitle(() => this.heading());
    // Reading again is harmless. Only the server ever decides the status.
    effect((onCleanup) => {
      const payment = this.payment();
      if (payment && OPEN_STATUSES.includes(payment.status)) {
        const timer = setInterval(() => {
          if (document.visibilityState === 'visible') {
            this.resource.reload();
          }
        }, CHECK_INTERVAL);
        onCleanup(() => clearInterval(timer));
      }
    });
  }

  protected async cancel(): Promise<void> {
    const merchantId = this.merchantId();
    if (merchantId) {
      const done = await this.cancellation.run(this.gateway.cancel(merchantId, this.id()));
      this.cancelling.set(false);
      if (done) {
        this.toaster.show(this.text().cancelRequested);
      }
      this.resource.reload();
    }
  }

  /** The API can add reasons, so an unknown one is shown as it is. */
  private describeFailure(code: string): string {
    const known: Readonly<Record<string, string>> = this.text().failures;
    return Object.hasOwn(known, code) ? known[code] : this.text().otherFailure(code);
  }
}
