import {
  ChangeDetectionStrategy,
  Component,
  computed,
  effect,
  inject,
  input,
  signal,
} from '@angular/core';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import {
  MERCHANT_STATUSES,
  MERCHANT_STATUS_NAMES,
  Merchant,
  MerchantAdministrationGateway,
  MerchantStatus,
  MerchantStatusBadge,
  STATUS_NAMES,
  StatusBadge,
  VERIFICATION_STATUSES,
  VerificationStatus,
} from '@alvorpay/administration';
import { SessionStore } from '@alvorpay/authentication';
import {
  Alert,
  Button,
  Card,
  Cell,
  DataTable,
  Dialog,
  EmptyState,
  SearchInput,
  Select,
  TableColumn,
  Toaster,
} from '@alvorpay/design-system/components';
import { PageContainer, PageHeader } from '@alvorpay/design-system/layouts';
import { PAYMENT_METHOD_NAMES } from '@alvorpay/payments';
import { Formatter, I18n, cursorList, cursorTrail, usePageTitle } from '@alvorpay/shared/services';
import { Action, ErrorState, ListPagination } from '@alvorpay/shared/ui';
import { NameForm } from '../name-form/name-form';
import { MERCHANTS_TEXTS } from './texts';

interface Filter {
  readonly name?: string;
  readonly status?: MerchantStatus;
  readonly verification?: VerificationStatus;
}

function knownStatus(value: string | undefined): MerchantStatus | undefined {
  return MERCHANT_STATUSES.find((status) => status === value);
}

function knownVerification(value: string | undefined): VerificationStatus | undefined {
  return VERIFICATION_STATUSES.find((status) => status === value);
}

@Component({
  selector: 'mm-merchants-page',
  imports: [
    Alert,
    Button,
    Card,
    Cell,
    DataTable,
    Dialog,
    EmptyState,
    ErrorState,
    ListPagination,
    MerchantStatusBadge,
    NameForm,
    PageContainer,
    PageHeader,
    ReactiveFormsModule,
    RouterLink,
    SearchInput,
    Select,
    StatusBadge,
  ],
  templateUrl: './merchants.html',
  styleUrl: './merchants.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class MerchantsPage {
  // From the address.
  readonly name = input<string>();
  readonly status = input(undefined, { transform: knownStatus });
  readonly verification = input(undefined, { transform: knownVerification });
  readonly cursor = input([], { transform: cursorTrail });

  private readonly gateway = inject(MerchantAdministrationGateway);
  private readonly session = inject(SessionStore);
  private readonly router = inject(Router);
  private readonly toaster = inject(Toaster);
  private readonly i18n = inject(I18n);
  private readonly statusNames = this.i18n.texts(MERCHANT_STATUS_NAMES);
  private readonly names = this.i18n.texts(STATUS_NAMES);
  protected readonly format = inject(Formatter);
  protected readonly text = this.i18n.texts(MERCHANTS_TEXTS);
  protected readonly canWrite = computed(() => this.session.can('platform:merchants:write'));
  protected readonly search = new FormControl('', { nonNullable: true });
  protected readonly registering = signal(false);
  protected readonly registration = new Action();

  private readonly current = computed<Filter>(() => ({
    name: this.name() || undefined,
    status: this.status(),
    verification: this.verification(),
  }));
  protected readonly filtered = computed(() => Object.values(this.current()).some(Boolean));
  protected readonly statuses = computed(() => [
    { value: '', label: this.text().all },
    ...MERCHANT_STATUSES.map((status) => ({ value: status, label: this.statusNames()[status] })),
  ]);
  protected readonly verifications = computed(() => [
    { value: '', label: this.text().anyVerification },
    ...VERIFICATION_STATUSES.map((status) => ({
      value: status,
      label: this.names().verification[status],
    })),
  ]);
  protected readonly list = cursorList<Merchant, Filter>({
    path: '/merchants',
    pageSize: 20,
    cursor: this.cursor,
    filter: this.current,
    load: (query) => this.gateway.merchants(query),
  });
  protected readonly columns = computed<readonly TableColumn[]>(() => {
    const text = this.text();
    return [
      { key: 'name', heading: text.name },
      { key: 'status', heading: text.status },
      { key: 'verification', heading: text.verification },
      { key: 'methods', heading: text.methods },
      { key: 'createdAt', heading: text.createdAt },
    ];
  });

  constructor() {
    usePageTitle(() => this.text().title);
    effect(() => this.search.setValue(this.name() ?? ''));
  }

  protected find(): void {
    this.list.filter({ ...this.current(), name: this.search.value.trim() });
  }

  protected chooseStatus(status: string): void {
    this.list.filter({ ...this.current(), status: knownStatus(status) });
  }

  protected chooseVerification(status: string): void {
    this.list.filter({ ...this.current(), verification: knownVerification(status) });
  }

  protected methodsOf(merchant: Merchant): string {
    return (
      merchant.paymentMethods.map((method) => PAYMENT_METHOD_NAMES[method]).join(', ') ||
      this.text().noMethods
    );
  }

  protected openRegistration(): void {
    this.registration.clear();
    this.registering.set(true);
  }

  protected async register(name: string): Promise<void> {
    const done = await this.registration.run(this.gateway.register(name));
    if (done) {
      this.toaster.show(this.text().registered);
      await this.router.navigate(['/merchants', done.value]);
    }
  }
}
