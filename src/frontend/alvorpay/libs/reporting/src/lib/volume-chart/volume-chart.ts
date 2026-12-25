import {
  ChangeDetectionStrategy,
  Component,
  DestroyRef,
  ElementRef,
  afterNextRender,
  computed,
  inject,
  input,
  signal,
  viewChild,
} from '@angular/core';
import { DailyVolume } from '@alvorpay/payments';
import { Formatter, I18n } from '@alvorpay/shared/services';
import { DASHBOARD_TEXTS } from '../dashboard/texts';
import { axisTicks, labelledIndexes } from './axis';

const HEIGHT = 320;
const MARGIN = { top: 12, right: 12, bottom: 28, left: 52 };
const WIDTH_PER_LABEL = 90;

/** Collected amounts per day, as a line. The pointer and the arrow keys pick a day. */
@Component({
  selector: 'rp-volume-chart',
  templateUrl: './volume-chart.html',
  styleUrl: './volume-chart.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class VolumeChart {
  readonly daily = input.required<readonly DailyVolume[]>();
  protected readonly format = inject(Formatter);
  protected readonly text = inject(I18n).texts(DASHBOARD_TEXTS);
  protected readonly height = HEIGHT;
  protected readonly margin = MARGIN;
  protected readonly baseline = HEIGHT - MARGIN.bottom;
  protected readonly width = signal(640);
  protected readonly activeIndex = signal<number | null>(null);
  private readonly frame = viewChild.required<ElementRef<HTMLElement>>('frame');

  protected readonly right = computed(() => this.width() - MARGIN.right);
  private readonly ticks = computed(() =>
    axisTicks(Math.max(...this.daily().map((entry) => entry.collected.amount), 0)),
  );
  protected readonly lines = computed(() =>
    this.ticks().map((amount) => ({
      y: this.y(amount),
      label: this.format.moneyCompact({
        amount: Math.round(amount),
        currency: this.daily()[0]?.collected.currency ?? 'MZN',
      }),
    })),
  );
  protected readonly points = computed(() => {
    const daily = this.daily();
    const plot = this.right() - MARGIN.left;
    return daily.map((entry, index) => ({
      ...entry,
      x: MARGIN.left + (daily.length === 1 ? plot / 2 : (index / (daily.length - 1)) * plot),
      y: this.y(entry.collected.amount),
    }));
  });
  protected readonly line = computed(() =>
    this.points()
      .map(({ x, y }, index) => `${index === 0 ? 'M' : 'L'}${x.toFixed(1)} ${y.toFixed(1)}`)
      .join(''),
  );
  protected readonly area = computed(() => {
    const points = this.points();
    return points.length < 2
      ? ''
      : `${this.line()}L${points[points.length - 1].x} ${this.baseline}L${points[0].x} ${this.baseline}Z`;
  });
  protected readonly days = computed(() => {
    const points = this.points();
    return labelledIndexes(points.length, Math.floor(this.width() / WIDTH_PER_LABEL)).map(
      (index) => points[index],
    );
  });
  protected readonly active = computed(() => {
    const index = this.activeIndex();
    return index === null ? null : (this.points()[index] ?? null);
  });
  /** A single day has no line to draw, so its point is always shown. */
  protected readonly marker = computed(
    () => this.active() ?? (this.points().length === 1 ? this.points()[0] : null),
  );

  /** What a screen reader says for the chosen day. */
  protected readonly description = computed(() => {
    const point = this.active() ?? this.points().at(-1);
    return point
      ? `${this.format.day(point.day, 'long')}: ${this.format.money(point.collected)}`
      : null;
  });

  constructor() {
    const destroyRef = inject(DestroyRef);
    afterNextRender(() => {
      const frame = this.frame().nativeElement;
      const observer = new ResizeObserver(() => this.width.set(Math.max(frame.clientWidth, 240)));
      observer.observe(frame);
      destroyRef.onDestroy(() => observer.disconnect());
    });
  }

  protected follow(event: PointerEvent): void {
    const x = event.clientX - this.frame().nativeElement.getBoundingClientRect().left;
    const distances = this.points().map((point) => Math.abs(point.x - x));
    this.activeIndex.set(distances.indexOf(Math.min(...distances)));
  }

  /** Only for the keyboard: a click has already chosen a day. */
  protected showLatest(): void {
    this.activeIndex.update((index) => index ?? this.points().length - 1);
  }

  protected handleKey(event: KeyboardEvent): void {
    const last = this.points().length - 1;
    const current = this.activeIndex() ?? last;
    const targets: Readonly<Record<string, number>> = {
      ArrowLeft: Math.max(0, current - 1),
      ArrowRight: Math.min(last, current + 1),
      Home: 0,
      End: last,
    };
    const target = targets[event.key];
    if (target !== undefined) {
      event.preventDefault();
      this.activeIndex.set(target);
    }
  }

  private y(amount: number): number {
    const ticks = this.ticks();
    const top = ticks[ticks.length - 1] || 1;
    return this.baseline - (amount / top) * (this.baseline - MARGIN.top);
  }
}
