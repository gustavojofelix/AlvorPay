import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';
import {
  PaymentStatus,
  PaymentStatusBadge,
  PaymentSummary,
  countPayments,
} from '@alvorpay/payments';
import { Formatter } from '@alvorpay/shared/services';

/** From good to bad, with what is still open in the middle. */
const ORDER: readonly PaymentStatus[] = [
  'SUCCEEDED',
  'PROCESSING',
  'PENDING',
  'CREATED',
  'EXPIRED',
  'CANCELLED',
  'FAILED',
];

/** One thin bar for the whole, and a list that carries the names and figures. */
@Component({
  selector: 'rp-status-distribution',
  imports: [PaymentStatusBadge],
  templateUrl: './status-distribution.html',
  styleUrl: './status-distribution.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class StatusDistribution {
  readonly summary = input.required<PaymentSummary>();
  protected readonly format = inject(Formatter);
  protected readonly parts = computed(() => {
    const summary = this.summary();
    const total = countPayments(summary);
    return ORDER.map((status) => ({
      status,
      count: summary.counts[status],
      share: total === 0 ? 0 : summary.counts[status] / total,
    })).filter((part) => part.count > 0);
  });
}
