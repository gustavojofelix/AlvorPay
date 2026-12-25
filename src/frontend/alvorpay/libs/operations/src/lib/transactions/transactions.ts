import { ChangeDetectionStrategy, Component, computed, effect, inject, input } from '@angular/core';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { MonitoredPayment, MonitoringGateway } from '@alvorpay/administration';
import { Button, Card, EmptyState, SearchInput, Select } from '@alvorpay/design-system/components';
import { PageContainer, PageHeader } from '@alvorpay/design-system/layouts';
import {
  PAYMENT_STATUSES,
  PAYMENT_STATUS_NAMES,
  PaymentStatus,
  PaymentsTable,
} from '@alvorpay/payments';
import { I18n, cursorList, cursorTrail, usePageTitle } from '@alvorpay/shared/services';
import { ErrorState, ListPagination } from '@alvorpay/shared/ui';
import { TRANSACTIONS_TEXTS } from './texts';

interface Filter {
  readonly reference?: string;
  readonly status?: PaymentStatus;
  readonly merchant?: string;
}

function knownStatus(value: string | undefined): PaymentStatus | undefined {
  return PAYMENT_STATUSES.find((status) => status === value);
}

/** The payments of every merchant. A link from a merchant can narrow them to that one. */
@Component({
  selector: 'op-transactions-page',
  imports: [
    Button,
    Card,
    EmptyState,
    ErrorState,
    ListPagination,
    PageContainer,
    PageHeader,
    PaymentsTable,
    ReactiveFormsModule,
    RouterLink,
    SearchInput,
    Select,
  ],
  templateUrl: './transactions.html',
  styleUrl: './transactions.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class TransactionsPage {
  // From the address.
  readonly reference = input<string>();
  readonly status = input(undefined, { transform: knownStatus });
  readonly merchant = input<string>();
  readonly cursor = input([], { transform: cursorTrail });

  private readonly gateway = inject(MonitoringGateway);
  private readonly i18n = inject(I18n);
  private readonly statusNames = this.i18n.texts(PAYMENT_STATUS_NAMES);
  protected readonly text = this.i18n.texts(TRANSACTIONS_TEXTS);
  protected readonly search = new FormControl('', { nonNullable: true });
  private readonly current = computed<Filter>(() => ({
    reference: this.reference() || undefined,
    status: this.status(),
    merchant: this.merchant() || undefined,
  }));
  protected readonly filtered = computed(() => Object.values(this.current()).some(Boolean));
  protected readonly statuses = computed(() => [
    { value: '', label: this.text().all },
    ...PAYMENT_STATUSES.map((status) => ({ value: status, label: this.statusNames()[status] })),
  ]);
  protected readonly list = cursorList<MonitoredPayment, Filter>({
    path: '/transactions',
    pageSize: 20,
    cursor: this.cursor,
    filter: this.current,
    load: (query) => this.gateway.payments(query),
  });

  constructor() {
    usePageTitle(() => this.text().title);
    effect(() => this.search.setValue(this.reference() ?? ''));
  }

  protected find(): void {
    this.list.filter({ ...this.current(), reference: this.search.value.trim() });
  }

  protected chooseStatus(status: string): void {
    this.list.filter({ ...this.current(), status: knownStatus(status) });
  }
}
