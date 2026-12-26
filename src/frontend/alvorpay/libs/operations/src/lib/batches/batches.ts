import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import {
  BATCH_STATUSES,
  BatchStatus,
  ProvidersGateway,
  ReconciliationBatch,
  ReconciliationGateway,
  STATUS_NAMES,
} from '@alvorpay/administration';
import { SessionStore } from '@alvorpay/authentication';
import { Alert, Button, Card, EmptyState, Select } from '@alvorpay/design-system/components';
import { PageContainer, PageHeader } from '@alvorpay/design-system/layouts';
import { I18n, cursorList, cursorTrail, usePageTitle } from '@alvorpay/shared/services';
import { ErrorState, ListPagination } from '@alvorpay/shared/ui';
import { BatchRequest } from '../batch-request/batch-request';
import { BatchesTable } from '../batches-table/batches-table';
import { RECONCILIATION_NAMES } from '../reconciliation-names';
import { BATCHES_TEXTS } from './texts';

interface Filter {
  readonly provider?: string;
  readonly status?: BatchStatus;
}

function knownStatus(value: string | undefined): BatchStatus | undefined {
  return BATCH_STATUSES.find((status) => status === value);
}

@Component({
  selector: 'op-batches-page',
  imports: [
    Alert,
    BatchRequest,
    BatchesTable,
    Button,
    Card,
    EmptyState,
    ErrorState,
    ListPagination,
    PageContainer,
    PageHeader,
    RouterLink,
    Select,
  ],
  templateUrl: './batches.html',
  styleUrl: './batches.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class BatchesPage {
  // From the address.
  readonly provider = input<string>();
  readonly status = input(undefined, { transform: knownStatus });
  readonly cursor = input([], { transform: cursorTrail });

  private readonly gateway = inject(ReconciliationGateway);
  private readonly session = inject(SessionStore);
  private readonly catalogue = inject(ProvidersGateway);
  private readonly i18n = inject(I18n);
  private readonly statusNames = this.i18n.texts(STATUS_NAMES);
  protected readonly names = this.i18n.texts(RECONCILIATION_NAMES);
  protected readonly text = this.i18n.texts(BATCHES_TEXTS);
  protected readonly canWrite = computed(() => this.session.can('platform:reconciliation:write'));

  private readonly known = rxResource({
    params: () => this.session.can('platform:providers:read') || undefined,
    stream: () => this.catalogue.providers(),
  });
  private readonly current = computed<Filter>(() => ({
    provider: this.provider() || undefined,
    status: this.status(),
  }));
  protected readonly filtered = computed(() => Object.values(this.current()).some(Boolean));
  protected readonly providers = computed(() => [
    { value: '', label: this.text().allProviders },
    ...(this.known.hasValue() ? this.known.value() : []).map(({ code, name }) => ({
      value: code,
      label: name,
    })),
  ]);
  protected readonly statuses = computed(() => [
    { value: '', label: this.text().allStatuses },
    ...BATCH_STATUSES.map((status) => ({ value: status, label: this.statusNames().batch[status] })),
  ]);
  protected readonly list = cursorList<ReconciliationBatch, Filter>({
    path: '/reconciliation',
    pageSize: 20,
    cursor: this.cursor,
    filter: this.current,
    load: (query) => this.gateway.batches(query),
  });
  protected readonly hasSimulated = computed(() =>
    this.list.rows().some(({ isSimulated }) => isSimulated),
  );

  constructor() {
    usePageTitle(() => this.text().title);
  }

  protected chooseStatus(status: string): void {
    this.narrow({ status: knownStatus(status) });
  }

  protected narrow(change: Filter): void {
    this.list.filter({ ...this.current(), ...change });
  }
}
