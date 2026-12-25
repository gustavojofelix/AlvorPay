import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';
import { MethodVolume, PAYMENT_METHOD_NAMES } from '@alvorpay/payments';
import { Formatter, I18n } from '@alvorpay/shared/services';
import { DASHBOARD_TEXTS } from '../dashboard/texts';

/** Bars from the largest to the smallest. One colour, because the length already says how much. */
@Component({
  selector: 'rp-method-breakdown',
  templateUrl: './method-breakdown.html',
  styleUrl: './method-breakdown.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class MethodBreakdown {
  readonly methods = input.required<readonly MethodVolume[]>();
  protected readonly format = inject(Formatter);
  protected readonly text = inject(I18n).texts(DASHBOARD_TEXTS);
  protected readonly names = PAYMENT_METHOD_NAMES;
  protected readonly bars = computed(() => {
    const sorted = [...this.methods()].sort((a, b) => b.collected.amount - a.collected.amount);
    const largest = sorted[0]?.collected.amount ?? 0;
    return sorted.map((volume) => ({
      ...volume,
      width: largest === 0 ? 0 : (volume.collected.amount / largest) * 100,
    }));
  });
}
