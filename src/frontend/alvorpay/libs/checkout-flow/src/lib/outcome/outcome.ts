import {
  ChangeDetectionStrategy,
  Component,
  ElementRef,
  afterNextRender,
  input,
  viewChild,
} from '@angular/core';
import { Icon, IconName } from '@alvorpay/design-system/icons';

/** The state of a payment in one sentence. Its heading takes the focus, so that it is read out. */
@Component({
  selector: 'chk-outcome',
  imports: [Icon],
  templateUrl: './outcome.html',
  styleUrl: './outcome.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: { '[class]': 'tone()' },
})
export class Outcome {
  readonly icon = input.required<IconName>();
  readonly tone = input.required<'success' | 'danger' | 'info'>();
  readonly heading = input.required<string>();
  private readonly title = viewChild.required<ElementRef<HTMLElement>>('title');

  constructor() {
    afterNextRender(() => this.title().nativeElement.focus());
  }
}
