import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { Icon, IconName } from '@alvorpay/design-system/icons';
import { Tone } from '../tone';

/** A status or label. The words carry the meaning, and the colour only supports them. */
@Component({
  selector: 'ds-badge',
  imports: [Icon],
  templateUrl: './badge.html',
  styleUrl: './badge.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: { '[class]': 'tone()' },
})
export class Badge {
  readonly tone = input<Tone>('neutral');
  readonly icon = input<IconName>();
}
