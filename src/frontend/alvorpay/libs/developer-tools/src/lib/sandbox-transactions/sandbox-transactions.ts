import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import { Router, RouterLink } from '@angular/router';
import { ApplicationPicker, ApplicationStore } from '@alvorpay/applications';
import { Button, Card, EmptyState, Pagination } from '@alvorpay/design-system/components';
import { PageContainer, PageHeader } from '@alvorpay/design-system/layouts';
import { PaymentsTable } from '@alvorpay/payments';
import {
  I18n,
  cursorTrail,
  defineTranslations,
  resetListOnChange,
  usePageTitle,
} from '@alvorpay/shared/services';
import { ErrorState } from '@alvorpay/shared/ui';
import { SandboxGateway } from '../sandbox-gateway';

const PAGE_SIZE = 20;
const ADDRESS = '/sandbox/transactions';

const TEXTS = defineTranslations({
  pt: {
    title: 'Transações de teste',
    description: 'Pagamentos do ambiente de testes. Nenhum envolve dinheiro.',
    refresh: 'Atualizar',
    create: 'Novo pagamento de teste',
    none: 'Esta aplicação ainda não tem pagamentos de teste',
    page: (page: number, count: number) =>
      `Página ${page} · ${count} ${count === 1 ? 'pagamento' : 'pagamentos'}`,
  },
  en: {
    title: 'Test transactions',
    description: 'Payments of the sandbox. None of them involves money.',
    refresh: 'Refresh',
    create: 'New test payment',
    none: 'This application has no test payments yet',
    page: (page, count) => `Page ${page} · ${count} ${count === 1 ? 'payment' : 'payments'}`,
  },
});

@Component({
  selector: 'dt-sandbox-transactions-page',
  imports: [
    ApplicationPicker,
    Button,
    Card,
    EmptyState,
    ErrorState,
    PageContainer,
    PageHeader,
    Pagination,
    PaymentsTable,
    RouterLink,
  ],
  templateUrl: './sandbox-transactions.html',
  styleUrl: './sandbox-transactions.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SandboxTransactionsPage {
  /** From the address. */
  readonly cursor = input([], { transform: cursorTrail });
  private readonly gateway = inject(SandboxGateway);
  private readonly router = inject(Router);
  protected readonly address = ADDRESS;
  protected readonly applicationId = inject(ApplicationStore).selectedId;
  protected readonly text = inject(I18n).texts(TEXTS);

  protected readonly page = rxResource({
    params: () => {
      const applicationId = this.applicationId();
      return applicationId
        ? { applicationId, limit: PAGE_SIZE, cursor: this.cursor().at(-1) }
        : undefined;
    },
    stream: ({ params }) => this.gateway.payments(params),
  });
  protected readonly payments = computed(() =>
    this.page.hasValue() ? this.page.value().items : [],
  );
  protected readonly nextCursor = computed(() =>
    this.page.hasValue() ? this.page.value().nextCursor : null,
  );
  protected readonly loading = computed(() => this.page.isLoading() && !this.page.hasValue());
  protected readonly summary = computed(() =>
    this.loading() ? '' : this.text().page(this.cursor().length + 1, this.payments().length),
  );

  constructor() {
    usePageTitle(() => this.text().title);
    resetListOnChange(this.applicationId, ADDRESS);
  }

  protected next(): void {
    const next = this.nextCursor();
    if (next) {
      this.open([...this.cursor(), next]);
    }
  }

  protected previous(): void {
    this.open(this.cursor().slice(0, -1));
  }

  private open(cursor: readonly string[]): void {
    void this.router.navigate([ADDRESS], {
      queryParams: { cursor: cursor.length > 0 ? cursor : null },
    });
  }
}
