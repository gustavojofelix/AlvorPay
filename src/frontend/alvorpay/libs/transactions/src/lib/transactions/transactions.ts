import { ChangeDetectionStrategy, Component, computed, effect, inject, input } from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import { FormControl, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { SessionStore } from '@alvorpay/authentication';
import {
  Button,
  Card,
  EmptyState,
  Pagination,
  SearchInput,
} from '@alvorpay/design-system/components';
import { PageContainer, PageHeader } from '@alvorpay/design-system/layouts';
import { PaymentsGateway, PaymentsTable } from '@alvorpay/payments';
import { I18n, usePageTitle } from '@alvorpay/shared/services';
import { ErrorState } from '@alvorpay/shared/ui';
import { TRANSACTIONS_TEXTS } from './texts';

const PAGE_SIZE = 20;

/**
 * The search and the page are in the address, so reloading and going back keep them.
 * The API can only search for a whole reference. It has no filter for status, method or date.
 */
@Component({
  selector: 'tx-transactions-page',
  imports: [
    Button,
    Card,
    EmptyState,
    ErrorState,
    PageContainer,
    PageHeader,
    Pagination,
    PaymentsTable,
    ReactiveFormsModule,
    RouterLink,
    SearchInput,
  ],
  templateUrl: './transactions.html',
  styleUrl: './transactions.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class TransactionsPage {
  /** From the address. */
  readonly reference = input<string>();
  /**
   * From the address: the cursor of every page after the first, up to this one.
   * A cursor only leads forward, so going back needs the earlier ones.
   */
  readonly cursor = input([], {
    transform: (value: string | readonly string[] | undefined): readonly string[] =>
      typeof value === 'string' ? [value] : (value ?? []),
  });

  private readonly gateway = inject(PaymentsGateway);
  private readonly router = inject(Router);
  private readonly session = inject(SessionStore);
  private readonly merchantId = computed(() => this.session.merchant()?.id);
  protected readonly text = inject(I18n).texts(TRANSACTIONS_TEXTS);
  protected readonly form = new FormGroup({
    reference: new FormControl('', { nonNullable: true }),
  });

  protected readonly page = rxResource({
    params: () => {
      const merchantId = this.merchantId();
      return merchantId
        ? {
            merchantId,
            limit: PAGE_SIZE,
            cursor: this.cursor().at(-1),
            merchantReference: this.reference() || undefined,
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
    effect(() => this.form.setValue({ reference: this.reference() ?? '' }));

    let shown = this.merchantId();
    effect(() => {
      const merchantId = this.merchantId();
      if (merchantId && shown && merchantId !== shown) {
        // The search and the page belong to the merchant that was open before.
        void this.router.navigate(['/transactions'], { replaceUrl: true });
      }
      shown = merchantId;
    });
  }

  protected search(): void {
    const reference = this.form.getRawValue().reference.trim();
    this.open(reference, []);
  }

  protected next(): void {
    const next = this.nextCursor();
    if (next) {
      this.open(this.reference(), [...this.cursor(), next]);
    }
  }

  protected previous(): void {
    this.open(this.reference(), this.cursor().slice(0, -1));
  }

  private open(reference: string | undefined, cursor: readonly string[]): void {
    void this.router.navigate(['/transactions'], {
      queryParams: { reference: reference || null, cursor: cursor.length > 0 ? cursor : null },
    });
  }
}
