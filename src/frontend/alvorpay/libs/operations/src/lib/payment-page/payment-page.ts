import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { MonitoringGateway } from '@alvorpay/administration';
import { Alert, Button, Card, Skeleton } from '@alvorpay/design-system/components';
import { PageContainer, PageHeader } from '@alvorpay/design-system/layouts';
import { OPEN_STATUSES, PaymentFacts, PaymentStatusBadge } from '@alvorpay/payments';
import { Formatter, I18n, usePageTitle } from '@alvorpay/shared/services';
import { ErrorState } from '@alvorpay/shared/ui';
import { PaymentEvents } from '../payment-events/payment-events';
import { PaymentRefunds } from '../payment-refunds/payment-refunds';
import { ProviderName } from '../provider-name/provider-name';
import { Review } from '../review/review';
import { PAYMENT_PAGE_TEXTS } from './texts';

@Component({
  selector: 'op-payment-page',
  imports: [
    Alert,
    Button,
    Card,
    ErrorState,
    PageContainer,
    PageHeader,
    PaymentEvents,
    PaymentFacts,
    PaymentRefunds,
    PaymentStatusBadge,
    ProviderName,
    Review,
    RouterLink,
    Skeleton,
  ],
  templateUrl: './payment-page.html',
  styleUrl: './payment-page.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PaymentPage {
  /** From the address. */
  readonly id = input.required<string>();
  private readonly gateway = inject(MonitoringGateway);
  protected readonly format = inject(Formatter);
  protected readonly text = inject(I18n).texts(PAYMENT_PAGE_TEXTS);

  protected readonly resource = rxResource({
    params: () => this.id(),
    stream: ({ params }) => this.gateway.payment(params),
  });
  protected readonly payment = computed(() =>
    this.resource.hasValue() ? this.resource.value() : null,
  );
  protected readonly unresolved = computed(() => {
    const payment = this.payment();
    return payment !== null && OPEN_STATUSES.includes(payment.status);
  });
  protected readonly heading = computed(
    () => this.payment()?.merchantReference ?? this.text().title,
  );
  protected readonly breadcrumbs = computed(() => [
    { label: this.text().transactions, link: '/transactions' },
    { label: this.heading() },
  ]);

  constructor() {
    usePageTitle(() => this.heading());
  }
}
