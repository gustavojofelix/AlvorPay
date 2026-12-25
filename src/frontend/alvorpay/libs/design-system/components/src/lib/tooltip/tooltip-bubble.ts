import { ChangeDetectionStrategy, Component, input } from '@angular/core';

/** Created by the tooltip directive. Do not use it directly. */
@Component({
  selector: 'ds-tooltip-bubble',
  templateUrl: './tooltip-bubble.html',
  styleUrl: './tooltip-bubble.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: {
    role: 'tooltip',
    '[id]': 'id()',
    '[style.left.px]': 'x()',
    '[style.top.px]': 'y()',
    '[class.below]': 'below()',
  },
})
export class TooltipBubble {
  readonly id = input.required<string>();
  readonly text = input.required<string>();
  readonly x = input.required<number>();
  readonly y = input.required<number>();
  readonly below = input.required<boolean>();
}
