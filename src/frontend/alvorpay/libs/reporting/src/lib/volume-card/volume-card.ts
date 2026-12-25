import { ChangeDetectionStrategy, Component, computed, inject, input, signal } from '@angular/core';
import { Card, Cell, DataTable, Skeleton, TableColumn } from '@alvorpay/design-system/components';
import { PaymentSummary } from '@alvorpay/payments';
import { Formatter, I18n } from '@alvorpay/shared/services';
import { countDays } from '@alvorpay/shared/utilities';
import { DASHBOARD_TEXTS } from '../dashboard/texts';
import { VolumeChart } from '../volume-chart/volume-chart';

/** The figure the dashboard leads with, and how it came about day by day. */
@Component({
  selector: 'rp-volume-card',
  imports: [Card, Cell, DataTable, Skeleton, VolumeChart],
  templateUrl: './volume-card.html',
  styleUrl: './volume-card.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class VolumeCard {
  /** Null while loading. */
  readonly summary = input.required<PaymentSummary | null>();
  protected readonly format = inject(Formatter);
  protected readonly text = inject(I18n).texts(DASHBOARD_TEXTS);
  protected readonly view = signal<'chart' | 'table'>('chart');
  protected readonly views = ['chart', 'table'] as const;

  protected readonly comparison = computed(() => {
    const summary = this.summary();
    if (!summary) {
      return null;
    }
    const before = summary.previouslyCollected.amount;
    if (before === 0) {
      return this.text().noComparison;
    }
    const change = (summary.collected.amount - before) / before;
    const sign = change > 0 ? '+' : '';
    return this.text().change(sign + this.format.percent(change), countDays(summary.range));
  });

  protected readonly rows = computed(() =>
    [...(this.summary()?.daily ?? [])].reverse().map((entry) => ({ id: entry.day, ...entry })),
  );
  protected readonly columns = computed<readonly TableColumn[]>(() => [
    { key: 'day', heading: this.text().day },
    { key: 'paid', heading: this.text().paid, numeric: true },
    { key: 'amount', heading: this.text().volume, numeric: true },
  ]);
}
