import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { BillingGateway, StatusBadge } from '@alvorpay/administration';
import { SessionStore } from '@alvorpay/authentication';
import {
  Alert,
  Button,
  Card,
  Cell,
  DataTable,
  EmptyState,
  Skeleton,
  TableColumn,
} from '@alvorpay/design-system/components';
import { PageContainer, PageHeader } from '@alvorpay/design-system/layouts';
import { Formatter, I18n, usePageTitle } from '@alvorpay/shared/services';
import { ErrorState } from '@alvorpay/shared/ui';
import { addDays } from '@alvorpay/shared/utilities';
import { BILLING_TEXTS } from '../billing-texts';
import { InvoiceActions } from '../invoice-actions/invoice-actions';
import { InvoiceLineForm } from '../invoice-line-form/invoice-line-form';
import { INVOICE_PAGE_TEXTS } from './texts';

/** One invoice with its lines and history. */
@Component({
  selector: 'bil-invoice-page',
  imports: [
    Alert,
    Button,
    Card,
    Cell,
    DataTable,
    EmptyState,
    ErrorState,
    InvoiceActions,
    InvoiceLineForm,
    PageContainer,
    PageHeader,
    RouterLink,
    Skeleton,
    StatusBadge,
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
  private readonly i18n = inject(I18n);
  protected readonly format = inject(Formatter);
  protected readonly shared = this.i18n.texts(BILLING_TEXTS);
  protected readonly text = this.i18n.texts(INVOICE_PAGE_TEXTS);
  protected readonly canWrite = computed(() => this.session.can('platform:billing:write'));
  protected readonly canSeeMerchants = computed(() => this.session.can('platform:merchants:read'));

  protected readonly resource = rxResource({
    params: () => this.id(),
    stream: ({ params }) => this.gateway.invoice(params),
  });
  private readonly invoice = computed(() =>
    this.resource.hasValue() ? this.resource.value() : null,
  );
  protected readonly heading = computed(() => {
    const number = this.invoice()?.number;
    return number ? this.text().invoice(number) : this.text().draft;
  });
  protected readonly breadcrumbs = computed(() => [
    { label: this.shared().billing, link: '/billing' },
    { label: this.heading() },
  ]);
  protected readonly period = computed(() => {
    const invoice = this.invoice();
    return invoice
      ? this.text().range(
          this.format.day(invoice.periodStart, 'long'),
          this.format.day(addDays(invoice.periodEnd, -1), 'long'),
        )
      : '';
  });
  // A table needs an ID for each row. These lists only ever grow at the end.
  protected readonly lines = computed(
    () => this.invoice()?.lines.map((line, index) => ({ ...line, id: `${index}` })) ?? [],
  );
  protected readonly history = computed(
    () => this.invoice()?.history.map((event, index) => ({ ...event, id: `${index}` })) ?? [],
  );
  protected readonly lineColumns = computed<readonly TableColumn[]>(() => {
    const text = this.text();
    return [
      { key: 'description', heading: text.description },
      { key: 'quantity', heading: text.quantity, numeric: true },
      { key: 'unitPrice', heading: text.unitPrice, numeric: true },
      { key: 'net', heading: text.net, numeric: true },
      { key: 'tax', heading: text.tax, numeric: true },
    ];
  });
  protected readonly historyColumns = computed<readonly TableColumn[]>(() => {
    const text = this.text();
    return [
      { key: 'when', heading: text.when },
      { key: 'status', heading: this.shared().status },
      { key: 'actor', heading: text.actor },
      { key: 'note', heading: text.note },
    ];
  });

  constructor() {
    usePageTitle(() => this.heading());
  }
}
