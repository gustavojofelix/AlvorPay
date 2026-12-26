import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import {
  FINDINGS,
  Finding,
  ReconciliationGateway,
  ReconciliationItem,
} from '@alvorpay/administration';
import { Button, Card, EmptyState, Select } from '@alvorpay/design-system/components';
import { PageContainer, PageHeader } from '@alvorpay/design-system/layouts';
import { I18n, cursorList, cursorTrail, usePageTitle } from '@alvorpay/shared/services';
import { ErrorState, ListPagination } from '@alvorpay/shared/ui';
import { ItemsTable } from '../items-table/items-table';
import { RECONCILIATION_NAMES } from '../reconciliation-names';
import { DISCREPANCIES_TEXTS } from './texts';

interface Filter {
  readonly batch?: string;
  readonly finding?: Finding;
  /** Without it, only the discrepancies that nobody resolved. */
  readonly show?: 'all';
}

function knownFinding(value: string | undefined): Finding | undefined {
  return FINDINGS.find((finding) => finding === value);
}

function knownShow(value: string | undefined): 'all' | undefined {
  return value === 'all' ? value : undefined;
}

@Component({
  selector: 'op-discrepancies-page',
  imports: [
    Button,
    Card,
    EmptyState,
    ErrorState,
    ItemsTable,
    ListPagination,
    PageContainer,
    PageHeader,
    RouterLink,
    Select,
  ],
  templateUrl: './discrepancies.html',
  styleUrl: './discrepancies.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class DiscrepanciesPage {
  // From the address.
  readonly batch = input<string>();
  readonly finding = input(undefined, { transform: knownFinding });
  readonly show = input(undefined, { transform: knownShow });
  readonly cursor = input([], { transform: cursorTrail });

  private readonly gateway = inject(ReconciliationGateway);
  private readonly i18n = inject(I18n);
  private readonly names = this.i18n.texts(RECONCILIATION_NAMES);
  protected readonly text = this.i18n.texts(DISCREPANCIES_TEXTS);
  private readonly current = computed<Filter>(() => ({
    batch: this.batch() || undefined,
    finding: this.finding(),
    show: this.show(),
  }));
  protected readonly filtered = computed(() => Object.values(this.current()).some(Boolean));
  protected readonly heading = computed(() =>
    this.show() ? this.text().allTitle : this.text().title,
  );
  protected readonly breadcrumbs = computed(() => [
    { label: this.names().reconciliation, link: '/reconciliation' },
    { label: this.heading() },
  ]);
  protected readonly choices = computed(() => [
    { value: '', label: this.text().onlyOpen },
    { value: 'all', label: this.text().everything },
  ]);
  protected readonly findings = computed(() => [
    { value: '', label: this.text().allFindings },
    ...FINDINGS.map((finding) => ({ value: finding, label: this.names().findings[finding] })),
  ]);
  protected readonly list = cursorList<ReconciliationItem, Filter>({
    path: '/reconciliation/items',
    pageSize: 20,
    cursor: this.cursor,
    filter: this.current,
    load: ({ show, ...query }) => this.gateway.items({ ...query, openOnly: show !== 'all' }),
  });

  constructor() {
    usePageTitle(() => this.heading());
  }

  protected chooseShown(value: string): void {
    this.list.filter({ ...this.current(), show: knownShow(value) });
  }

  protected chooseFinding(value: string): void {
    this.list.filter({ ...this.current(), finding: knownFinding(value) });
  }
}
