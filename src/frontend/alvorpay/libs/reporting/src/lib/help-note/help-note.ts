import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { Tooltip } from '@alvorpay/design-system/components';
import { Icon } from '@alvorpay/design-system/icons';

/** A small button that explains a figure on hover, focus or touch. */
@Component({
  selector: 'rp-help-note',
  imports: [Icon, Tooltip],
  templateUrl: './help-note.html',
  styleUrl: './help-note.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class HelpNote {
  readonly label = input.required<string>();
  readonly text = input.required<string>();
}
