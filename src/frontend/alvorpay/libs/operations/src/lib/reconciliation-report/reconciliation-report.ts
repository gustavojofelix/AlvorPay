import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import { MAX_REPORT_DAYS, ProvidersGateway, ReconciliationGateway } from '@alvorpay/administration';
import { SessionStore } from '@alvorpay/authentication';
import {
  Alert,
  Card,
  DatePicker,
  EmptyState,
  Field,
  Select,
  Skeleton,
} from '@alvorpay/design-system/components';
import { PageContainer, PageHeader } from '@alvorpay/design-system/layouts';
import { Clock, I18n, usePageTitle } from '@alvorpay/shared/services';
import { ErrorState } from '@alvorpay/shared/ui';
import { countDays, lastDays } from '@alvorpay/shared/utilities';
import { BatchesTable } from '../batches-table/batches-table';
import { FindingTotals } from '../finding-totals/finding-totals';
import { RECONCILIATION_NAMES } from '../reconciliation-names';
import { REPORT_TEXTS } from './texts';

const DAYS_AT_FIRST = 30;

@Component({
  selector: 'op-reconciliation-report-page',
  imports: [
    Alert,
    BatchesTable,
    Card,
    DatePicker,
    EmptyState,
    ErrorState,
    Field,
    FindingTotals,
    PageContainer,
    PageHeader,
    Select,
    Skeleton,
  ],
  templateUrl: './reconciliation-report.html',
  styleUrl: './reconciliation-report.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ReconciliationReportPage {
  private readonly gateway = inject(ReconciliationGateway);
  private readonly catalogue = inject(ProvidersGateway);
  private readonly session = inject(SessionStore);
  private readonly i18n = inject(I18n);
  protected readonly names = this.i18n.texts(RECONCILIATION_NAMES);
  protected readonly text = this.i18n.texts(REPORT_TEXTS);
  protected readonly maxDays = MAX_REPORT_DAYS;
  protected readonly today = inject(Clock).today();

  private readonly initial = lastDays(DAYS_AT_FIRST, this.today);
  protected readonly from = signal(this.initial.from);
  protected readonly to = signal(this.initial.to);
  protected readonly provider = signal('');
  /** Null when the server would refuse it. */
  protected readonly range = computed(() => {
    const range = { from: this.from(), to: this.to() };
    const days = range.from && range.to ? countDays(range) : 0;
    return days >= 1 && days <= MAX_REPORT_DAYS ? range : null;
  });
  protected readonly report = rxResource({
    params: () => {
      const range = this.range();
      return range ? { range, provider: this.provider() || undefined } : undefined;
    },
    stream: ({ params }) => this.gateway.report(params.range, params.provider),
  });
  private readonly known = rxResource({
    params: () => this.session.can('platform:providers:read') || undefined,
    stream: () => this.catalogue.providers(),
  });
  protected readonly providers = computed(() => [
    { value: '', label: this.text().allProviders },
    ...(this.known.hasValue() ? this.known.value() : []).map(({ code, name }) => ({
      value: code,
      label: name,
    })),
  ]);
  protected readonly breadcrumbs = computed(() => [
    { label: this.names().reconciliation, link: '/reconciliation' },
    { label: this.text().title },
  ]);

  constructor() {
    usePageTitle(() => this.text().title);
  }
}
