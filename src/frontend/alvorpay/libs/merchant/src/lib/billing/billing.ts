import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { NEVER } from 'rxjs';
import { SessionStore } from '@alvorpay/authentication';
import {
  Card,
  Cell,
  DataTable,
  EmptyState,
  Skeleton,
  TableColumn,
} from '@alvorpay/design-system/components';
import { PageContainer, PageHeader } from '@alvorpay/design-system/layouts';
import {
  Formatter,
  I18n,
  cursorList,
  cursorTrail,
  resetListOnChange,
  usePageTitle,
} from '@alvorpay/shared/services';
import { ErrorState, ListPagination } from '@alvorpay/shared/ui';
import { BillingGateway } from './billing-gateway';
import { InvoiceStatusBadge } from './invoice-status-badge/invoice-status-badge';
import { BILLING_TEXTS } from './texts';

/** What AlvorPay charges the merchant. Nothing is paid here. */
@Component({
  selector: 'mc-billing-page',
  imports: [
    Card,
    Cell,
    DataTable,
    EmptyState,
    ErrorState,
    InvoiceStatusBadge,
    ListPagination,
    PageContainer,
    PageHeader,
    RouterLink,
    Skeleton,
  ],
  templateUrl: './billing.html',
  styleUrl: './billing.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class BillingPage {
  /** From the address. */
  readonly cursor = input([], { transform: cursorTrail });
  private readonly gateway = inject(BillingGateway);
  private readonly session = inject(SessionStore);
  private readonly merchantId = computed(() => this.session.merchant()?.id);
  protected readonly format = inject(Formatter);
  protected readonly text = inject(I18n).texts(BILLING_TEXTS);

  protected readonly subscription = rxResource({
    params: () => this.merchantId(),
    stream: ({ params }) => this.gateway.subscription(params),
  });
  protected readonly invoices = cursorList({
    path: '/billing',
    pageSize: 20,
    cursor: this.cursor,
    filter: () => ({}),
    load: (request) => {
      const merchantId = this.merchantId();
      return merchantId ? this.gateway.invoices(merchantId, request) : NEVER;
    },
  });
  protected readonly columns = computed<readonly TableColumn[]>(() => {
    const text = this.text();
    return [
      { key: 'number', heading: text.number },
      { key: 'period', heading: text.period },
      { key: 'status', heading: text.status },
      { key: 'dueOn', heading: text.dueOn },
      { key: 'total', heading: text.total, numeric: true },
    ];
  });

  constructor() {
    usePageTitle(() => this.text().title);
    resetListOnChange(this.merchantId, '/billing');
  }

  protected describeInterval(interval: string): string {
    const known: Readonly<Record<string, string>> = this.text().intervals;
    return Object.hasOwn(known, interval) ? known[interval] : interval;
  }
}
