import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { SessionStore } from '@alvorpay/authentication';
import { Alert, Button, Card, Skeleton, Tone } from '@alvorpay/design-system/components';
import { PageContainer, PageHeader } from '@alvorpay/design-system/layouts';
import {
  OPEN_STATUSES,
  PAYMENT_FIELD_NAMES,
  PAYMENT_METHOD_NAMES,
  PaymentStatusBadge,
  PaymentsGateway,
} from '@alvorpay/payments';
import { Formatter, I18n, usePageTitle } from '@alvorpay/shared/services';
import { ErrorState } from '@alvorpay/shared/ui';
import { PAYMENT_DETAILS_TEXTS } from './texts';

@Component({
  selector: 'tx-payment-details-page',
  imports: [
    Alert,
    Button,
    Card,
    ErrorState,
    PageContainer,
    PageHeader,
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
  private readonly session = inject(SessionStore);
  private readonly i18n = inject(I18n);
  private readonly merchantId = computed(() => this.session.merchant()?.id);
  protected readonly format = inject(Formatter);
  protected readonly text = this.i18n.texts(PAYMENT_DETAILS_TEXTS);
  protected readonly names = this.i18n.texts(PAYMENT_FIELD_NAMES);
  protected readonly methodNames = PAYMENT_METHOD_NAMES;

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
  }

  /** The API can add reasons, so an unknown one is shown as it is. */
  private describeFailure(code: string): string {
    const known: Readonly<Record<string, string>> = this.text().failures;
    return Object.hasOwn(known, code) ? known[code] : this.text().otherFailure(code);
  }
}
