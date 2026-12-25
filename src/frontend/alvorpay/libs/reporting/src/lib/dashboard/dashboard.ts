import { ChangeDetectionStrategy, Component, computed, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import {
  Button,
  Card,
  Cell,
  DataTable,
  EmptyState,
  Skeleton,
  StatCard,
  TableColumn,
} from '@alvorpay/design-system/components';
import { DashboardLayout, PageContainer, PageHeader } from '@alvorpay/design-system/layouts';
import {
  OPEN_STATUSES,
  PAYMENT_METHOD_NAMES,
  PaymentStatusBadge,
  countPayments,
  successRate,
} from '@alvorpay/payments';
import { Formatter, I18n, usePageTitle } from '@alvorpay/shared/services';
import { ErrorState } from '@alvorpay/shared/ui';
import { HelpNote } from '../help-note/help-note';
import { MethodBreakdown } from '../method-breakdown/method-breakdown';
import { RangePicker } from '../range-picker/range-picker';
import { StatusDistribution } from '../status-distribution/status-distribution';
import { VolumeCard } from '../volume-card/volume-card';
import { DashboardStore } from './dashboard-store';
import { DASHBOARD_TEXTS } from './texts';

@Component({
  selector: 'rp-dashboard-page',
  imports: [
    Button,
    Card,
    Cell,
    DashboardLayout,
    DataTable,
    EmptyState,
    ErrorState,
    HelpNote,
    MethodBreakdown,
    PageContainer,
    PageHeader,
    PaymentStatusBadge,
    RangePicker,
    RouterLink,
    Skeleton,
    StatCard,
    StatusDistribution,
    VolumeCard,
  ],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [DashboardStore],
})
export class DashboardPage {
  protected readonly store = inject(DashboardStore);
  protected readonly format = inject(Formatter);
  protected readonly text = inject(I18n).texts(DASHBOARD_TEXTS);
  protected readonly methodNames = PAYMENT_METHOD_NAMES;

  /** Null while loading, which the cards show as a placeholder. */
  protected readonly figures = computed(() => {
    const summary = this.store.summary();
    if (!summary) {
      return null;
    }
    const rate = successRate(summary);
    return {
      total: this.format.number(countPayments(summary)),
      succeeded: this.format.number(summary.counts.SUCCEEDED),
      failed: this.format.number(summary.counts.FAILED),
      open: this.format.number(countPayments(summary, OPEN_STATUSES)),
      successRate: rate === null ? '–' : this.format.percent(rate),
    };
  });

  protected readonly isEmpty = computed(() => {
    const summary = this.store.summary();
    return summary !== null && countPayments(summary) === 0;
  });

  protected readonly columns = computed<readonly TableColumn[]>(() => {
    const text = this.text();
    return [
      { key: 'reference', heading: text.reference },
      { key: 'method', heading: text.method },
      { key: 'customer', heading: text.customer },
      { key: 'status', heading: text.status },
      { key: 'date', heading: text.date },
      { key: 'amount', heading: text.amount, numeric: true },
    ];
  });

  constructor() {
    usePageTitle(() => this.text().title);
  }
}
