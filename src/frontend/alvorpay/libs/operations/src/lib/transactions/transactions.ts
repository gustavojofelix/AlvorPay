import { ChangeDetectionStrategy, Component, computed, effect, inject, input } from '@angular/core';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { MerchantPicker, MonitoredPayment, MonitoringGateway } from '@alvorpay/administration';
import {
  Button,
  Card,
  DatePicker,
  EmptyState,
  Field,
  SearchInput,
  Select,
} from '@alvorpay/design-system/components';
import { PageContainer, PageHeader } from '@alvorpay/design-system/layouts';
import {
  PAYMENT_METHODS,
  PAYMENT_METHOD_NAMES,
  PAYMENT_STATUSES,
  PAYMENT_STATUS_NAMES,
  PaymentMethod,
  PaymentStatus,
  PaymentsTable,
} from '@alvorpay/payments';
import { Clock, I18n, cursorList, cursorTrail, usePageTitle } from '@alvorpay/shared/services';
import { ErrorState, ListPagination } from '@alvorpay/shared/ui';
import { TRANSACTIONS_TEXTS } from './texts';

interface Filter {
  readonly reference?: string;
  readonly status?: PaymentStatus;
  readonly method?: PaymentMethod;
  readonly merchant?: string;
  readonly from?: string;
  readonly to?: string;
}

function knownStatus(value: string | undefined): PaymentStatus | undefined {
  return PAYMENT_STATUSES.find((status) => status === value);
}

function knownMethod(value: string | undefined): PaymentMethod | undefined {
  return PAYMENT_METHODS.find((method) => method === value);
}

/** The payments of every merchant. A link from a merchant can narrow them to that one. */
@Component({
  selector: 'op-transactions-page',
  imports: [
    Button,
    Card,
    DatePicker,
    EmptyState,
    ErrorState,
    Field,
    ListPagination,
    MerchantPicker,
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
  readonly method = input(undefined, { transform: knownMethod });
  readonly merchant = input<string>();
  readonly from = input<string>();
  readonly to = input<string>();
  readonly cursor = input([], { transform: cursorTrail });

  private readonly gateway = inject(MonitoringGateway);
  private readonly i18n = inject(I18n);
  private readonly statusNames = this.i18n.texts(PAYMENT_STATUS_NAMES);
  protected readonly today = inject(Clock).today();
  protected readonly text = this.i18n.texts(TRANSACTIONS_TEXTS);
  protected readonly search = new FormControl('', { nonNullable: true });
  private readonly current = computed<Filter>(() => ({
    reference: this.reference() || undefined,
    status: this.status(),
    method: this.method(),
    merchant: this.merchant() || undefined,
    from: this.from() || undefined,
    to: this.to() || undefined,
  }));
  protected readonly filtered = computed(() => Object.values(this.current()).some(Boolean));
  protected readonly statuses = computed(() => [
    { value: '', label: this.text().all },
    ...PAYMENT_STATUSES.map((status) => ({ value: status, label: this.statusNames()[status] })),
  ]);
  protected readonly methods = computed(() => [
    { value: '', label: this.text().allMethods },
    ...PAYMENT_METHODS.map((method) => ({ value: method, label: PAYMENT_METHOD_NAMES[method] })),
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
    this.narrow({ reference: this.search.value.trim() });
  }

  protected chooseStatus(status: string): void {
    this.narrow({ status: knownStatus(status) });
  }

  protected chooseMethod(method: string): void {
    this.narrow({ method: knownMethod(method) });
  }

  protected narrow(change: Filter): void {
    this.list.filter({ ...this.current(), ...change });
  }
}
