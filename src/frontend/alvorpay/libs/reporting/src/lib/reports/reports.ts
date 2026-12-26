import { ChangeDetectionStrategy, Component, computed, inject, linkedSignal } from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import { ApplicationStore } from '@alvorpay/applications';
import { SessionStore } from '@alvorpay/authentication';
import {
  Card,
  Cell,
  DataTable,
  Select,
  Skeleton,
  StatCard,
  TableColumn,
} from '@alvorpay/design-system/components';
import { PageContainer, PageHeader } from '@alvorpay/design-system/layouts';
import {
  PAYMENT_METHOD_NAMES,
  PaymentReportsGateway,
  StatusDistribution,
  countPayments,
  successRate,
} from '@alvorpay/payments';
import { Clock, Formatter, I18n, usePageTitle } from '@alvorpay/shared/services';
import { ErrorState } from '@alvorpay/shared/ui';
import { lastDays } from '@alvorpay/shared/utilities';
import { RangePicker } from '../range-picker/range-picker';
import { VolumeCard } from '../volume-card/volume-card';
import { REPORTS_TEXTS } from './texts';

/** The totals of a period, for the whole merchant or one application. The server adds them up. */
@Component({
  selector: 'rp-reports-page',
  imports: [
    Card,
    Cell,
    DataTable,
    ErrorState,
    PageContainer,
    PageHeader,
    RangePicker,
    Select,
    Skeleton,
    StatCard,
    StatusDistribution,
    VolumeCard,
  ],
  templateUrl: './reports.html',
  styleUrl: './reports.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ReportsPage {
  private readonly gateway = inject(PaymentReportsGateway);
  private readonly session = inject(SessionStore);
  private readonly merchantId = computed(() => this.session.merchant()?.id);
  private readonly today = inject(Clock).today();
  protected readonly applications = inject(ApplicationStore);
  protected readonly format = inject(Formatter);
  protected readonly text = inject(I18n).texts(REPORTS_TEXTS);
  protected readonly methodNames = PAYMENT_METHOD_NAMES;

  protected readonly range = linkedSignal(() => lastDays(30, this.today));
  /** Empty for all of them. An application belongs to one merchant. */
  protected readonly applicationId = linkedSignal({
    source: this.merchantId,
    computation: () => '',
  });
  protected readonly choices = computed(() => [
    { value: '', label: this.text().allApplications },
    ...this.applications.applications().map(({ id, name }) => ({ value: id, label: name })),
  ]);
  protected readonly report = rxResource({
    params: () => {
      const merchantId = this.merchantId();
      return merchantId
        ? { merchantId, range: this.range(), applicationId: this.applicationId() || undefined }
        : undefined;
    },
    stream: ({ params }) =>
      this.gateway.summarise(params.merchantId, params.range, params.applicationId),
  });
  protected readonly summary = computed(() =>
    this.report.hasValue() ? this.report.value() : null,
  );
  protected readonly figures = computed(() => {
    const summary = this.summary();
    if (!summary) {
      return null;
    }
    const rate = successRate(summary);
    return {
      collected: this.format.money(summary.collected),
      refunded: this.format.money(summary.refunded),
      payments: this.format.number(countPayments(summary)),
      successRate: rate === null ? '–' : this.format.percent(rate),
    };
  });
  protected readonly methods = computed(() =>
    (this.summary()?.methods ?? []).map((row) => ({ id: row.method, ...row })),
  );
  protected readonly columns = computed<readonly TableColumn[]>(() => {
    const text = this.text();
    return [
      { key: 'method', heading: text.method },
      { key: 'paid', heading: text.paid, numeric: true },
      { key: 'collected', heading: text.collected, numeric: true },
    ];
  });

  constructor() {
    usePageTitle(() => this.text().title);
  }
}
