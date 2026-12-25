import { ChangeDetectionStrategy, Component, computed, inject } from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { MonitoringGateway, OVERVIEW_DAYS } from '@alvorpay/administration';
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
import { ReviewsTable } from '../reviews-table/reviews-table';
import { DASHBOARD_TEXTS } from './texts';

const REVIEWS_SHOWN = 5;
const PAYMENTS_SHOWN = 8;

/** What staff should look at first. Each part loads alone, so one failure leaves the others. */
@Component({
  selector: 'op-dashboard-page',
  imports: [
    Button,
    Card,
    DashboardLayout,
    EmptyState,
    ErrorState,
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
  private readonly gateway = inject(MonitoringGateway);
  private readonly format = inject(Formatter);
  protected readonly text = inject(I18n).texts(DASHBOARD_TEXTS);
  protected readonly days = OVERVIEW_DAYS;

  protected readonly overview = rxResource({ stream: () => this.gateway.overview() });
  protected readonly reviews = rxResource({
    stream: () => this.gateway.openReviews({ limit: REVIEWS_SHOWN }),
  });
  protected readonly payments = rxResource({
    stream: () => this.gateway.payments({ limit: PAYMENTS_SHOWN }),
  });
  protected readonly loading = computed(
    () => this.overview.isLoading() || this.reviews.isLoading() || this.payments.isLoading(),
  );
  protected readonly openReviews = computed(() =>
    this.reviews.hasValue() ? this.reviews.value().items : [],
  );
  protected readonly recent = computed(() =>
    this.payments.hasValue() ? this.payments.value().items : [],
  );

  /** Null while loading, which the cards show as a placeholder. */
  protected readonly figures = computed(() => {
    if (!this.overview.hasValue()) {
      return null;
    }
    const overview = this.overview.value();
    const rate = successRate(overview);
    return {
      overview,
      hasPayments: countPayments(overview) > 0,
      openReviews: this.format.number(overview.openReviews),
      inProgress: this.format.number(countPayments(overview, OPEN_STATUSES)),
      successRate: rate === null ? '–' : this.format.percent(rate),
      deadWebhooks: this.format.number(overview.deadWebhooks),
      activeMerchants: this.format.number(overview.activeMerchants),
      suspended: this.text().suspended(
        this.format.number(overview.suspendedMerchants),
        overview.suspendedMerchants === 1,
      ),
    };
  });

  constructor() {
    usePageTitle(() => this.text().title);
  }

  protected reload(): void {
    this.overview.reload();
    this.reviews.reload();
    this.payments.reload();
  }
}
