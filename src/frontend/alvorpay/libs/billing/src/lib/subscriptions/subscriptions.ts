import { ChangeDetectionStrategy, Component, computed, inject, input, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import {
  BillingGateway,
  MerchantPicker,
  StatusBadge,
  Subscription,
} from '@alvorpay/administration';
import { SessionStore } from '@alvorpay/authentication';
import {
  Alert,
  Button,
  Card,
  Cell,
  ConfirmDialog,
  DataTable,
  EmptyState,
  Select,
  TableColumn,
  Toaster,
} from '@alvorpay/design-system/components';
import { PageContainer, PageHeader } from '@alvorpay/design-system/layouts';
import { Formatter, I18n, cursorList, cursorTrail, usePageTitle } from '@alvorpay/shared/services';
import { Action, ErrorState, ListPagination } from '@alvorpay/shared/ui';
import { BILLING_TEXTS } from '../billing-texts';
import { SubscriptionStart } from '../subscription-start/subscription-start';
import { SUBSCRIPTIONS_TEXTS } from './texts';

interface Filter {
  readonly merchant?: string;
  readonly active?: 'yes';
}

function knownActive(value: string | undefined): 'yes' | undefined {
  return value === 'yes' ? value : undefined;
}

@Component({
  selector: 'bil-subscriptions-page',
  imports: [
    Alert,
    Button,
    Card,
    Cell,
    ConfirmDialog,
    DataTable,
    EmptyState,
    ErrorState,
    ListPagination,
    MerchantPicker,
    PageContainer,
    PageHeader,
    RouterLink,
    Select,
    StatusBadge,
    SubscriptionStart,
  ],
  templateUrl: './subscriptions.html',
  styleUrl: './subscriptions.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SubscriptionsPage {
  // From the address.
  readonly merchant = input<string>();
  readonly active = input(undefined, { transform: knownActive });
  readonly cursor = input([], { transform: cursorTrail });

  private readonly gateway = inject(BillingGateway);
  private readonly session = inject(SessionStore);
  private readonly toaster = inject(Toaster);
  private readonly i18n = inject(I18n);
  protected readonly format = inject(Formatter);
  protected readonly shared = this.i18n.texts(BILLING_TEXTS);
  protected readonly text = this.i18n.texts(SUBSCRIPTIONS_TEXTS);
  protected readonly canWrite = computed(() => this.session.can('platform:billing:write'));
  protected readonly chosen = signal<Subscription | null>(null);
  protected readonly cancelling = new Action(this.chosen);
  private readonly current = computed<Filter>(() => ({
    merchant: this.merchant() || undefined,
    active: this.active(),
  }));
  protected readonly filtered = computed(() => Object.values(this.current()).some(Boolean));
  protected readonly choices = computed(() => [
    { value: '', label: this.text().everything },
    { value: 'yes', label: this.text().onlyActive },
  ]);
  protected readonly breadcrumbs = computed(() => [
    { label: this.shared().billing, link: '/billing' },
    { label: this.shared().subscriptions },
  ]);
  protected readonly list = cursorList<Subscription, Filter>({
    path: '/billing/subscriptions',
    pageSize: 20,
    cursor: this.cursor,
    filter: this.current,
    load: ({ active, ...query }) =>
      this.gateway.subscriptions({ ...query, activeOnly: active === 'yes' }),
  });
  protected readonly columns = computed<readonly TableColumn[]>(() => {
    const text = this.text();
    return [
      { key: 'merchant', heading: this.shared().merchant },
      { key: 'plan', heading: text.plan },
      { key: 'status', heading: this.shared().status },
      { key: 'since', heading: text.since },
      { key: 'next', heading: text.next },
      ...(this.canWrite() ? [{ key: 'actions', heading: text.actions }] : []),
    ];
  });

  constructor() {
    usePageTitle(() => this.shared().subscriptions);
  }

  protected chooseActive(value: string): void {
    this.narrow({ active: knownActive(value) });
  }

  protected narrow(change: Filter): void {
    this.list.filter({ ...this.current(), ...change });
  }

  protected async cancel({ id }: Subscription): Promise<void> {
    if (await this.cancelling.run(this.gateway.cancelSubscription(id))) {
      this.chosen.set(null);
      this.toaster.show(this.text().cancelled);
      this.list.reload();
    }
  }
}
