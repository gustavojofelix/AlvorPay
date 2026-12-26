import { ChangeDetectionStrategy, Component, computed, effect, inject, input } from '@angular/core';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import {
  DELIVERY_STATUSES,
  DeliveriesGateway,
  DeliveryStatus,
  MerchantPicker,
  MonitoredDelivery,
  STATUS_NAMES,
  StatusBadge,
  WEBHOOK_EVENTS,
} from '@alvorpay/administration';
import {
  Button,
  Card,
  Cell,
  DataTable,
  EmptyState,
  SearchInput,
  Select,
  TableColumn,
} from '@alvorpay/design-system/components';
import { PageContainer, PageHeader } from '@alvorpay/design-system/layouts';
import { Formatter, I18n, cursorList, cursorTrail, usePageTitle } from '@alvorpay/shared/services';
import { ErrorState, ListPagination } from '@alvorpay/shared/ui';
import { DELIVERIES_TEXTS } from './texts';

interface Filter {
  readonly payment?: string;
  readonly status?: DeliveryStatus;
  readonly event?: string;
  readonly merchant?: string;
  readonly webhook?: string;
}

function knownStatus(value: string | undefined): DeliveryStatus | undefined {
  return DELIVERY_STATUSES.find((status) => status === value);
}

/** The webhooks of every merchant. */
@Component({
  selector: 'op-deliveries-page',
  imports: [
    Button,
    Card,
    Cell,
    DataTable,
    EmptyState,
    ErrorState,
    ListPagination,
    MerchantPicker,
    PageContainer,
    PageHeader,
    ReactiveFormsModule,
    RouterLink,
    SearchInput,
    Select,
    StatusBadge,
  ],
  templateUrl: './deliveries.html',
  styleUrl: './deliveries.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class DeliveriesPage {
  // From the address.
  readonly payment = input<string>();
  readonly status = input(undefined, { transform: knownStatus });
  readonly event = input<string>();
  readonly merchant = input<string>();
  readonly webhook = input<string>();
  readonly cursor = input([], { transform: cursorTrail });

  private readonly gateway = inject(DeliveriesGateway);
  private readonly i18n = inject(I18n);
  private readonly names = this.i18n.texts(STATUS_NAMES);
  protected readonly format = inject(Formatter);
  protected readonly text = this.i18n.texts(DELIVERIES_TEXTS);
  protected readonly search = new FormControl('', { nonNullable: true });
  private readonly current = computed<Filter>(() => ({
    payment: this.payment() || undefined,
    status: this.status(),
    event: this.event() || undefined,
    merchant: this.merchant() || undefined,
    webhook: this.webhook() || undefined,
  }));
  protected readonly filtered = computed(() => Object.values(this.current()).some(Boolean));
  protected readonly statuses = computed(() => [
    { value: '', label: this.text().allStatuses },
    ...DELIVERY_STATUSES.map((status) => ({
      value: status,
      label: this.names().delivery[status],
    })),
  ]);
  protected readonly events = computed(() => [
    { value: '', label: this.text().allEvents },
    ...WEBHOOK_EVENTS.map((event) => ({ value: event, label: event })),
  ]);
  protected readonly list = cursorList<MonitoredDelivery, Filter>({
    path: '/webhook-deliveries',
    pageSize: 20,
    cursor: this.cursor,
    filter: this.current,
    load: (query) => this.gateway.deliveries(query),
  });
  protected readonly columns = computed<readonly TableColumn[]>(() => {
    const text = this.text();
    return [
      { key: 'event', heading: text.event },
      { key: 'merchant', heading: text.merchant },
      { key: 'status', heading: text.status },
      { key: 'attempts', heading: text.attempts, numeric: true },
      { key: 'date', heading: text.createdAt },
    ];
  });

  constructor() {
    usePageTitle(() => this.text().title);
    effect(() => this.search.setValue(this.payment() ?? ''));
  }

  protected find(): void {
    this.narrow({ payment: this.search.value.trim() });
  }

  protected chooseStatus(status: string): void {
    this.narrow({ status: knownStatus(status) });
  }

  protected narrow(change: Filter): void {
    this.list.filter({ ...this.current(), ...change });
  }
}
