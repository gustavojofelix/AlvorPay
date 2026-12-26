import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';
import { MOCK_PROVIDER, MethodRoute } from '@alvorpay/administration';
import { Badge, Cell, DataTable, TableColumn } from '@alvorpay/design-system/components';
import { PAYMENT_METHOD_NAMES } from '@alvorpay/payments';
import { Formatter, I18n, defineTranslations } from '@alvorpay/shared/services';

const TEXTS = defineTranslations({
  pt: {
    caption: 'Métodos de pagamento',
    method: 'Método',
    provider: 'Operador',
    mock: 'Simulado',
    noProvider: 'Sem operador',
    statusQuery: 'Consulta de estado',
    yes: 'Sim',
    no: 'Não',
    succeeded: 'Pagos',
    failed: 'Falhados',
    open: 'Em curso',
  },
  en: {
    caption: 'Payment methods',
    method: 'Method',
    provider: 'Provider',
    mock: 'Simulated',
    noProvider: 'No provider',
    statusQuery: 'Status query',
    yes: 'Yes',
    no: 'No',
    succeeded: 'Paid',
    failed: 'Failed',
    open: 'In progress',
  },
});

/** Which provider handles each payment method now, and what became of the recent payments. */
@Component({
  selector: 'op-method-routes',
  imports: [Badge, Cell, DataTable],
  templateUrl: './method-routes.html',
  styleUrl: './method-routes.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class MethodRoutes {
  /** Null while loading. */
  readonly routes = input.required<readonly MethodRoute[] | null>();
  protected readonly format = inject(Formatter);
  protected readonly text = inject(I18n).texts(TEXTS);
  protected readonly methodNames = PAYMENT_METHOD_NAMES;
  protected readonly mock = MOCK_PROVIDER;
  protected readonly rows = computed(() =>
    (this.routes() ?? []).map((route) => ({ ...route, id: route.method })),
  );
  protected readonly columns = computed<readonly TableColumn[]>(() => {
    const text = this.text();
    return [
      { key: 'method', heading: text.method },
      { key: 'provider', heading: text.provider },
      { key: 'statusQuery', heading: text.statusQuery },
      { key: 'succeeded', heading: text.succeeded, numeric: true },
      { key: 'failed', heading: text.failed, numeric: true },
      { key: 'open', heading: text.open, numeric: true },
    ];
  });
}
