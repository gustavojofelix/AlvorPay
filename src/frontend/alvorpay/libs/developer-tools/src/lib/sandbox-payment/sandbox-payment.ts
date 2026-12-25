import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import { ApplicationPicker, ApplicationStore } from '@alvorpay/applications';
import { Button, Card, Skeleton } from '@alvorpay/design-system/components';
import { PageContainer, PageHeader } from '@alvorpay/design-system/layouts';
import {
  OPEN_STATUSES,
  PAYMENT_METHOD_NAMES,
  PaymentDto,
  PaymentStatusBadge,
  toPayment,
} from '@alvorpay/payments';
import { Formatter, I18n, defineTranslations, usePageTitle } from '@alvorpay/shared/services';
import { ErrorState } from '@alvorpay/shared/ui';
import { isSuccess } from '../api-exchange';
import { Exchange } from '../exchange/exchange';
import { SandboxGateway } from '../sandbox-gateway';

const TEXTS = defineTranslations({
  pt: {
    title: 'Pagamento de teste',
    payments: 'Transações de teste',
    refresh: 'Ler novamente',
    current: 'Estado atual',
    open: 'O estado ainda pode mudar. Leia o pagamento novamente para acompanhar.',
    inspection: 'Pedido e resposta',
    inspectionDescription: 'A leitura deste pagamento pela API.',
  },
  en: {
    title: 'Test payment',
    payments: 'Test transactions',
    refresh: 'Read again',
    current: 'Current status',
    open: 'The status can still change. Read the payment again to follow it.',
    inspection: 'Request and response',
    inspectionDescription: 'How this payment is read through the API.',
  },
});

/** Reads a test payment through the API, and shows how. */
@Component({
  selector: 'dt-sandbox-payment-page',
  imports: [
    ApplicationPicker,
    Button,
    Card,
    ErrorState,
    Exchange,
    PageContainer,
    PageHeader,
    PaymentStatusBadge,
    Skeleton,
  ],
  templateUrl: './sandbox-payment.html',
  styleUrl: './sandbox-payment.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SandboxPaymentPage {
  /** From the address. */
  readonly id = input.required<string>();
  private readonly gateway = inject(SandboxGateway);
  protected readonly applicationId = inject(ApplicationStore).selectedId;
  protected readonly format = inject(Formatter);
  protected readonly text = inject(I18n).texts(TEXTS);
  protected readonly methodNames = PAYMENT_METHOD_NAMES;

  protected readonly resource = rxResource({
    params: () => {
      const applicationId = this.applicationId();
      return applicationId ? { applicationId, id: this.id() } : undefined;
    },
    stream: ({ params }) => this.gateway.readPayment(params.applicationId, params.id),
  });
  protected readonly exchange = computed(() =>
    this.resource.hasValue() ? this.resource.value() : null,
  );
  /** Null when the API did not answer with a payment. */
  protected readonly payment = computed(() => {
    const exchange = this.exchange();
    return exchange && isSuccess(exchange)
      ? toPayment(JSON.parse(exchange.responseBody) as PaymentDto)
      : null;
  });
  protected readonly isOpen = computed(() => {
    const payment = this.payment();
    return payment !== null && OPEN_STATUSES.includes(payment.status);
  });
  protected readonly heading = computed(
    () => this.payment()?.merchantReference ?? this.text().title,
  );
  protected readonly breadcrumbs = computed(() => [
    { label: this.text().payments, link: '/sandbox/transactions' },
    { label: this.heading() },
  ]);

  constructor() {
    usePageTitle(() => this.heading());
  }
}
