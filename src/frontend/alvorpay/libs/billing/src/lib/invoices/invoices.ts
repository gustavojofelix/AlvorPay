import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import {
  BillingGateway,
  INVOICE_STATUSES,
  Invoice,
  InvoiceStatus,
  MerchantPicker,
  STATUS_NAMES,
  StatusBadge,
} from '@alvorpay/administration';
import { SessionStore } from '@alvorpay/authentication';
import {
  Alert,
  Button,
  Card,
  Cell,
  DataTable,
  EmptyState,
  Select,
  TableColumn,
} from '@alvorpay/design-system/components';
import { PageContainer, PageHeader } from '@alvorpay/design-system/layouts';
import { Formatter, I18n, cursorList, cursorTrail, usePageTitle } from '@alvorpay/shared/services';
import { ErrorState, ListPagination } from '@alvorpay/shared/ui';
import { BILLING_TEXTS } from '../billing-texts';
import { InvoiceDraft } from '../invoice-draft/invoice-draft';
import { INVOICES_TEXTS } from './texts';

interface Filter {
  readonly merchant?: string;
  readonly status?: InvoiceStatus;
}

function knownStatus(value: string | undefined): InvoiceStatus | undefined {
  return INVOICE_STATUSES.find((status) => status === value);
}

@Component({
  selector: 'bil-invoices-page',
  imports: [
    Alert,
    Button,
    Card,
    Cell,
    DataTable,
    EmptyState,
    ErrorState,
    InvoiceDraft,
    ListPagination,
    MerchantPicker,
    PageContainer,
    PageHeader,
    RouterLink,
    Select,
    StatusBadge,
  ],
  templateUrl: './invoices.html',
  styleUrl: './invoices.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class InvoicesPage {
  // From the address.
  readonly merchant = input<string>();
  readonly status = input(undefined, { transform: knownStatus });
  readonly cursor = input([], { transform: cursorTrail });

  private readonly gateway = inject(BillingGateway);
  private readonly session = inject(SessionStore);
  private readonly i18n = inject(I18n);
  private readonly names = this.i18n.texts(STATUS_NAMES);
  protected readonly format = inject(Formatter);
  protected readonly shared = this.i18n.texts(BILLING_TEXTS);
  protected readonly text = this.i18n.texts(INVOICES_TEXTS);
  protected readonly canWrite = computed(() => this.session.can('platform:billing:write'));
  private readonly current = computed<Filter>(() => ({
    merchant: this.merchant() || undefined,
    status: this.status(),
  }));
  protected readonly filtered = computed(() => Object.values(this.current()).some(Boolean));
  protected readonly statuses = computed(() => [
    { value: '', label: this.text().allStatuses },
    ...INVOICE_STATUSES.map((status) => ({ value: status, label: this.names().invoice[status] })),
  ]);
  protected readonly list = cursorList<Invoice, Filter>({
    path: '/billing',
    pageSize: 20,
    cursor: this.cursor,
    filter: this.current,
    load: (query) => this.gateway.invoices(query),
  });
  protected readonly columns = computed<readonly TableColumn[]>(() => [
    { key: 'number', heading: this.text().number },
    { key: 'merchant', heading: this.shared().merchant },
    { key: 'status', heading: this.shared().status },
    { key: 'due', heading: this.text().due },
    { key: 'total', heading: this.text().total, numeric: true },
  ]);

  constructor() {
    usePageTitle(() => this.shared().billing);
  }

  protected chooseStatus(status: string): void {
    this.narrow({ status: knownStatus(status) });
  }

  protected narrow(change: Filter): void {
    this.list.filter({ ...this.current(), ...change });
  }
}
