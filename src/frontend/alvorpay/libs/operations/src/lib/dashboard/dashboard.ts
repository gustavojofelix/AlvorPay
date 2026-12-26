import { ChangeDetectionStrategy, Component, computed, inject } from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { DashboardGateway, MonitoringGateway } from '@alvorpay/administration';
import { SessionStore } from '@alvorpay/authentication';
import { Button, Card, EmptyState, Skeleton, StatCard } from '@alvorpay/design-system/components';
import { DashboardLayout, PageContainer, PageHeader } from '@alvorpay/design-system/layouts';
import {
  OPEN_STATUSES,
  PaymentsTable,
  StatusDistribution,
  countPayments,
  successRate,
} from '@alvorpay/payments';
import { Formatter, I18n, usePageTitle } from '@alvorpay/shared/services';
import { ErrorState } from '@alvorpay/shared/ui';
import { FiguresCard } from '../figures-card/figures-card';
import { MethodRoutes } from '../method-routes/method-routes';
import { ReviewsTable } from '../reviews-table/reviews-table';
import { DASHBOARD_TEXTS } from './texts';

const REVIEWS_SHOWN = 5;
const PAYMENTS_SHOWN = 8;
/** Sending runs every few seconds, so a longer delay means that something is wrong. */
const LATE_AFTER_SECONDS = 300;

/**
 * What staff should look at first. Each part loads alone, so one failure leaves the others, and
 * only with its own permission.
 */
@Component({
  selector: 'op-dashboard-page',
  imports: [
    Button,
    Card,
    DashboardLayout,
    EmptyState,
    ErrorState,
    FiguresCard,
    MethodRoutes,
    PageContainer,
    PageHeader,
    PaymentsTable,
    ReviewsTable,
    RouterLink,
    Skeleton,
    StatCard,
    StatusDistribution,
  ],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class DashboardPage {
  private readonly dashboard = inject(DashboardGateway);
  private readonly gateway = inject(MonitoringGateway);
  private readonly session = inject(SessionStore);
  private readonly format = inject(Formatter);
  protected readonly text = inject(I18n).texts(DASHBOARD_TEXTS);

  protected readonly canSeePayments = computed(() => this.session.can('platform:payments:read'));
  protected readonly canSeeMerchants = computed(() => this.session.can('platform:merchants:read'));
  protected readonly canSeeWebhooks = computed(() => this.session.can('platform:webhooks:read'));
  protected readonly canSeeProviders = computed(() => this.session.can('platform:providers:read'));
  protected readonly canSeeReconciliation = computed(() =>
    this.session.can('platform:reconciliation:read'),
  );
  protected readonly canSeeBilling = computed(() => this.session.can('platform:billing:read'));

  protected readonly payments = rxResource({ stream: () => this.dashboard.paymentFigures() });
  protected readonly merchants = rxResource({ stream: () => this.dashboard.merchantFigures() });
  protected readonly webhooks = rxResource({ stream: () => this.dashboard.webhookFigures() });
  protected readonly reconciliation = rxResource({
    params: () => this.canSeeReconciliation() || undefined,
    stream: () => this.dashboard.reconciliationFigures(),
  });
  protected readonly billing = rxResource({
    params: () => this.canSeeBilling() || undefined,
    stream: () => this.dashboard.billingFigures(),
  });
  protected readonly reviews = rxResource({
    params: () => this.canSeePayments() || undefined,
    stream: () => this.gateway.openReviews({ limit: REVIEWS_SHOWN }),
  });
  protected readonly latest = rxResource({
    params: () => this.canSeePayments() || undefined,
    stream: () => this.gateway.payments({ limit: PAYMENTS_SHOWN }),
  });
  private readonly parts = [
    this.payments,
    this.merchants,
    this.webhooks,
    this.reconciliation,
    this.billing,
    this.reviews,
    this.latest,
  ];
  protected readonly loading = computed(() => this.parts.some((part) => part.isLoading()));

  protected readonly openReviews = computed(() =>
    this.reviews.hasValue() ? this.reviews.value().items : [],
  );
  protected readonly recent = computed(() =>
    this.latest.hasValue() ? this.latest.value().items : [],
  );

  /** Null while loading, which the cards show as a placeholder. */
  protected readonly figures = computed(() => {
    if (!this.payments.hasValue()) {
      return null;
    }
    const overview = this.payments.value();
    const rate = successRate(overview);
    const text = this.text();
    return {
      overview,
      hasPayments: countPayments(overview) > 0,
      days: text.days(overview.days),
      openReviews: this.format.number(overview.openReviews),
      inProgress: this.format.number(countPayments(overview, OPEN_STATUSES)),
      openRefunds: this.format.number(overview.openRefunds),
      successRate: rate === null ? '–' : this.format.percent(rate),
      volume: [
        { label: text.period, value: text.days(overview.days) },
        { label: text.collected, value: this.format.money(overview.collected) },
        { label: text.refunded, value: this.format.money(overview.refunded) },
      ],
    };
  });

  protected readonly merchantFigures = computed(() => {
    if (!this.merchants.hasValue()) {
      return null;
    }
    const { active, suspended, awaitingVerification } = this.merchants.value();
    const text = this.text();
    return [
      { label: text.activeMerchants, value: this.format.number(active) },
      { label: text.suspendedMerchants, value: this.format.number(suspended) },
      { label: text.awaitingVerification, value: this.format.number(awaitingVerification) },
    ];
  });

  protected readonly webhooksLate = computed(
    () => this.webhooks.hasValue() && this.webhooks.value().mostOverdueSeconds > LATE_AFTER_SECONDS,
  );
  protected readonly webhookFigures = computed(() => {
    if (!this.webhooks.hasValue()) {
      return null;
    }
    const figures = this.webhooks.value();
    const text = this.text();
    const minutes = Math.ceil(figures.mostOverdueSeconds / 60);
    return [
      { label: text.activeWebhooks, value: this.format.number(figures.activeWebhooks) },
      { label: text.pendingDeliveries, value: this.format.number(figures.pendingDeliveries) },
      { label: text.deadDeliveries, value: this.format.number(figures.deadDeliveries) },
      {
        label: text.overdue,
        value: minutes > 0 ? text.minutes(this.format.number(minutes)) : text.noDelay,
      },
    ];
  });

  protected readonly reconciliationFigures = computed(() => {
    if (!this.reconciliation.hasValue()) {
      return null;
    }
    const { openDiscrepancies, failedDays, lastCompletedAt } = this.reconciliation.value();
    const text = this.text();
    return [
      { label: text.openDiscrepancies, value: this.format.number(openDiscrepancies) },
      { label: text.failedDays, value: this.format.number(failedDays) },
      {
        label: text.lastCompleted,
        value: lastCompletedAt ? this.format.dateTime(lastCompletedAt) : text.never,
      },
    ];
  });

  protected readonly billingFigures = computed(() => {
    if (!this.billing.hasValue()) {
      return null;
    }
    const figures = this.billing.value();
    const text = this.text();
    return [
      { label: text.activeSubscriptions, value: this.format.number(figures.activeSubscriptions) },
      { label: text.drafts, value: this.format.number(figures.drafts) },
      { label: text.unpaid, value: this.format.number(figures.unpaid) },
      { label: text.overdueInvoices, value: this.format.number(figures.overdue) },
      { label: text.unpaidTotal, value: this.format.money(figures.unpaidTotal) },
    ];
  });

  constructor() {
    usePageTitle(() => this.text().title);
  }

  protected reload(): void {
    this.parts.forEach((part) => part.reload());
  }
}
