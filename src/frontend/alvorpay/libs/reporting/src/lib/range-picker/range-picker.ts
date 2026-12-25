import { ChangeDetectionStrategy, Component, computed, inject, model, signal } from '@angular/core';
import { Button, DatePicker, Dialog, Field, Select } from '@alvorpay/design-system/components';
import { DateRange } from '@alvorpay/shared/models';
import { Clock, Formatter, I18n, defineTranslations } from '@alvorpay/shared/services';
import { countDays, lastDays } from '@alvorpay/shared/utilities';

const PRESETS = [1, 7, 30, 90] as const;
const CUSTOM = 'custom';
export const LONGEST_RANGE_IN_DAYS = 366;

const TEXTS = defineTranslations({
  pt: {
    label: 'Período',
    today: 'Hoje',
    lastDays: (days: number) => `Últimos ${days} dias`,
    custom: 'Escolher datas…',
    dialog: 'Escolher período',
    from: 'De',
    to: 'Até',
    apply: 'Aplicar',
    incomplete: 'Escolha as duas datas.',
    reversed: 'A data final tem de ser igual ou posterior à inicial.',
    future: 'A data final não pode ser no futuro.',
    tooLong: `Escolha no máximo ${LONGEST_RANGE_IN_DAYS} dias.`,
  },
  en: {
    label: 'Period',
    today: 'Today',
    lastDays: (days) => `Last ${days} days`,
    custom: 'Choose dates…',
    dialog: 'Choose a period',
    from: 'From',
    to: 'To',
    apply: 'Apply',
    incomplete: 'Choose both dates.',
    reversed: 'The end date must be the same as the start date or later.',
    future: 'The end date cannot be in the future.',
    tooLong: `Choose at most ${LONGEST_RANGE_IN_DAYS} days.`,
  },
});

@Component({
  selector: 'rp-range-picker',
  imports: [Button, DatePicker, Dialog, Field, Select],
  templateUrl: './range-picker.html',
  styleUrl: './range-picker.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class RangePicker {
  readonly range = model.required<DateRange>();
  private readonly format = inject(Formatter);
  protected readonly text = inject(I18n).texts(TEXTS);
  protected readonly today = inject(Clock).today();
  protected readonly dialogOpen = signal(false);
  protected readonly from = signal('');
  protected readonly to = signal('');
  protected readonly showError = signal(false);

  private readonly preset = computed(() =>
    PRESETS.find((days) => {
      const { from, to } = lastDays(days, this.today);
      return from === this.range().from && to === this.range().to;
    }),
  );
  protected readonly selected = computed(() => this.preset()?.toString() ?? 'current');
  protected readonly options = computed(() => {
    const { from, to } = this.range();
    return [
      ...PRESETS.map((days) => ({
        value: days.toString(),
        label: days === 1 ? this.text().today : this.text().lastDays(days),
      })),
      ...(this.preset() === undefined
        ? [{ value: 'current', label: `${this.format.day(from)} – ${this.format.day(to)}` }]
        : []),
      { value: CUSTOM, label: this.text().custom },
    ];
  });

  protected readonly error = computed(() => {
    const range = { from: this.from(), to: this.to() };
    if (!range.from || !range.to) {
      return this.text().incomplete;
    }
    if (range.to < range.from) {
      return this.text().reversed;
    }
    if (range.to > this.today) {
      return this.text().future;
    }
    return countDays(range) > LONGEST_RANGE_IN_DAYS ? this.text().tooLong : null;
  });

  protected choose(value: string, control: Select): void {
    if (value === CUSTOM) {
      // The list goes back to the period in use until new dates are applied.
      control.value.set(this.selected());
      this.from.set(this.range().from);
      this.to.set(this.range().to);
      this.showError.set(false);
      this.dialogOpen.set(true);
    } else if (value !== 'current') {
      this.range.set(lastDays(Number(value), this.today));
    }
  }

  protected apply(): void {
    this.showError.set(true);
    if (this.error() === null) {
      this.range.set({ from: this.from(), to: this.to() });
      this.dialogOpen.set(false);
    }
  }
}
