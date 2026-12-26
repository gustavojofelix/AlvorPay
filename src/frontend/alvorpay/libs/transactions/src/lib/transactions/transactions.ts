import {
  ChangeDetectionStrategy,
  Component,
  computed,
  effect,
  inject,
  input,
  signal,
} from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import { FormControl, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { SessionStore } from '@alvorpay/authentication';
import {
  Button,
  Card,
  DatePicker,
  EmptyState,
  Field,
  Pagination,
  SearchInput,
  Select,
} from '@alvorpay/design-system/components';
import { PageContainer, PageHeader } from '@alvorpay/design-system/layouts';
import {
  PAYMENT_METHODS,
  PAYMENT_METHOD_NAMES,
  PAYMENT_STATUSES,
  PAYMENT_STATUS_NAMES,
  PaymentsGateway,
  PaymentsTable,
} from '@alvorpay/payments';
import {
  Clock,
  I18n,
  cursorTrail,
  resetListOnChange,
  usePageTitle,
} from '@alvorpay/shared/services';
import { ErrorState } from '@alvorpay/shared/ui';
import { TRANSACTIONS_TEXTS } from './texts';

const PAGE_SIZE = 20;

/** A filter from the address that the API would refuse counts as none. */
const known =
  <T extends string>(values: readonly T[]) =>
  (value: string | undefined): T | undefined =>
    values.find((candidate) => candidate === value);

interface Filters {
  readonly reference?: string;
  readonly status?: string;
  readonly method?: string;
  readonly from?: string;
  readonly to?: string;
}

/**
 * The filters and the page are in the address, so reloading and going back keep them.
 * The API can only search for a whole reference.
 */
@Component({
  selector: 'tx-transactions-page',
  imports: [
    Button,
    Card,
    DatePicker,
    EmptyState,
    ErrorState,
    Field,
    PageContainer,
    PageHeader,
    Pagination,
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
  /** From the address. */
  readonly reference = input<string>();
  readonly status = input(undefined, { transform: known(PAYMENT_STATUSES) });
  readonly method = input(undefined, { transform: known(PAYMENT_METHODS) });
  readonly from = input<string>();
  readonly to = input<string>();
  readonly cursor = input([], { transform: cursorTrail });

  private readonly gateway = inject(PaymentsGateway);
  private readonly router = inject(Router);
  private readonly session = inject(SessionStore);
  private readonly merchantId = computed(() => this.session.merchant()?.id);
  private readonly i18n = inject(I18n);
  private readonly statusNames = this.i18n.texts(PAYMENT_STATUS_NAMES);
  protected readonly text = this.i18n.texts(TRANSACTIONS_TEXTS);
  protected readonly today = inject(Clock).today();
  protected readonly form = new FormGroup({
    reference: new FormControl('', { nonNullable: true }),
    status: new FormControl('', { nonNullable: true }),
    method: new FormControl('', { nonNullable: true }),
    from: new FormControl('', { nonNullable: true }),
    to: new FormControl('', { nonNullable: true }),
  });
  protected readonly statuses = computed(() => [
    { value: '', label: this.text().all },
    ...PAYMENT_STATUSES.map((status) => ({ value: status, label: this.statusNames()[status] })),
  ]);
  protected readonly methods = computed(() => [
    { value: '', label: this.text().all },
    ...PAYMENT_METHODS.map((method) => ({ value: method, label: PAYMENT_METHOD_NAMES[method] })),
  ]);
  private readonly filters = computed<Filters>(() => ({
    reference: this.reference(),
    status: this.status(),
    method: this.method(),
    from: this.from(),
    to: this.to(),
  }));
  protected readonly filtered = computed(() => Object.values(this.filters()).some(Boolean));
  protected readonly reversed = signal(false);

  protected readonly page = rxResource({
    params: () => {
      const merchantId = this.merchantId();
      return merchantId
        ? {
            merchantId,
            limit: PAGE_SIZE,
            cursor: this.cursor().at(-1),
            merchantReference: this.reference() || undefined,
            status: this.status(),
            method: this.method(),
            from: this.from() || undefined,
            to: this.to() || undefined,
          }
        : undefined;
    },
    stream: ({ params }) => this.gateway.list(params),
  });
  protected readonly payments = computed(() =>
    this.page.hasValue() ? this.page.value().items : [],
  );
  protected readonly nextCursor = computed(() =>
    this.page.hasValue() ? this.page.value().nextCursor : null,
  );
  /** Only the first load of a page. Refreshing keeps the rows in place. */
  protected readonly loading = computed(() => this.page.isLoading() && !this.page.hasValue());
  protected readonly summary = computed(() =>
    this.loading() ? '' : this.text().page(this.cursor().length + 1, this.payments().length),
  );

  constructor() {
    usePageTitle(() => this.text().title);
    effect(() => {
      const { reference = '', status = '', method = '', from = '', to = '' } = this.filters();
      this.form.setValue({ reference, status, method, from, to });
    });
    resetListOnChange(this.merchantId, '/transactions');
  }

  protected search(): void {
    const values = this.form.getRawValue();
    this.reversed.set(!!values.from && !!values.to && values.to < values.from);
    if (!this.reversed()) {
      this.open({ ...values, reference: values.reference.trim() }, []);
    }
  }

  protected next(): void {
    const next = this.nextCursor();
    if (next) {
      this.open(this.filters(), [...this.cursor(), next]);
    }
  }

  protected previous(): void {
    this.open(this.filters(), this.cursor().slice(0, -1));
  }

  private open(filters: Filters, cursor: readonly string[]): void {
    const filled = Object.entries(filters).map(([name, value]) => [name, value || null]);
    void this.router.navigate(['/transactions'], {
      queryParams: { ...Object.fromEntries(filled), cursor: cursor.length > 0 ? cursor : null },
    });
  }
}
