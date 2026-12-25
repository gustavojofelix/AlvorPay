import { ChangeDetectionStrategy, Component, computed, inject } from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import { MOCK_PROVIDER, MonitoringGateway, OVERVIEW_DAYS } from '@alvorpay/administration';
import {
  Alert,
  Badge,
  Button,
  Card,
  Cell,
  DataTable,
  TableColumn,
} from '@alvorpay/design-system/components';
import { PageContainer, PageHeader } from '@alvorpay/design-system/layouts';
import { PAYMENT_METHOD_NAMES } from '@alvorpay/payments';
import { Formatter, I18n, usePageTitle } from '@alvorpay/shared/services';
import { ErrorState } from '@alvorpay/shared/ui';
import { PROVIDERS_TEXTS } from './texts';

@Component({
  selector: 'op-providers-page',
  imports: [Alert, Badge, Button, Card, Cell, DataTable, ErrorState, PageContainer, PageHeader],
  templateUrl: './providers.html',
  styleUrl: './providers.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ProvidersPage {
  private readonly gateway = inject(MonitoringGateway);
  protected readonly format = inject(Formatter);
  protected readonly text = inject(I18n).texts(PROVIDERS_TEXTS);
  protected readonly methodNames = PAYMENT_METHOD_NAMES;
  protected readonly mock = MOCK_PROVIDER;
  protected readonly days = OVERVIEW_DAYS;

  protected readonly resource = rxResource({ stream: () => this.gateway.providers() });
  protected readonly rows = computed(() =>
    this.resource.hasValue()
      ? this.resource.value().map((route) => ({ ...route, id: route.method }))
      : [],
  );
  protected readonly loading = computed(
    () => this.resource.isLoading() && !this.resource.hasValue(),
  );
  /** Said only when the answer shows it, so the notice goes away once a real provider is added. */
  protected readonly noneReal = computed(
    () =>
      this.resource.hasValue() &&
      this.rows().every(({ provider }) => provider === null || provider === MOCK_PROVIDER),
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

  constructor() {
    usePageTitle(() => this.text().title);
  }
}
