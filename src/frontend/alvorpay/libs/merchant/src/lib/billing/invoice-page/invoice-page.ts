import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import { SessionStore } from '@alvorpay/authentication';
import { Card, Cell, DataTable, Skeleton, TableColumn } from '@alvorpay/design-system/components';
import { PageContainer, PageHeader } from '@alvorpay/design-system/layouts';
import { Formatter, I18n, usePageTitle } from '@alvorpay/shared/services';
import { ErrorState } from '@alvorpay/shared/ui';
import { BillingGateway } from '../billing-gateway';
import { InvoiceStatusBadge } from '../invoice-status-badge/invoice-status-badge';
import { BILLING_TEXTS } from '../texts';

@Component({
  selector: 'mc-invoice-page',
  imports: [
    Card,
    Cell,
    DataTable,
    ErrorState,
    InvoiceStatusBadge,
    PageContainer,
    PageHeader,
    Skeleton,
  ],
  templateUrl: './invoice-page.html',
  styleUrl: './invoice-page.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class InvoicePage {
  /** From the address. */
  readonly id = input.required<string>();
  private readonly gateway = inject(BillingGateway);
  private readonly session = inject(SessionStore);
  protected readonly format = inject(Formatter);
  protected readonly text = inject(I18n).texts(BILLING_TEXTS);

  protected readonly resource = rxResource({
    params: () => {
      const merchantId = this.session.merchant()?.id;
      return merchantId ? { merchantId, id: this.id() } : undefined;
    },
    stream: ({ params }) => this.gateway.invoice(params.merchantId, params.id),
  });
  protected readonly invoice = computed(() =>
    this.resource.hasValue() ? this.resource.value() : null,
  );
  protected readonly heading = computed(() => this.invoice()?.number ?? this.text().invoice);
  protected readonly breadcrumbs = computed(() => [
    { label: this.text().title, link: '/billing' },
    { label: this.heading() },
  ]);
  protected readonly rows = computed(() =>
    (this.invoice()?.lines ?? []).map((line, index) => ({ id: index.toString(), ...line })),
  );
  protected readonly columns = computed<readonly TableColumn[]>(() => {
    const text = this.text();
    return [
      { key: 'description', heading: text.line },
      { key: 'quantity', heading: text.quantity, numeric: true },
      { key: 'unitPrice', heading: text.unitPrice, numeric: true },
      { key: 'tax', heading: text.tax, numeric: true },
      { key: 'net', heading: text.net, numeric: true },
    ];
  });

  constructor() {
    usePageTitle(() => this.heading());
  }
}
