import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';
import { IconButton } from '@alvorpay/design-system/components';

/** Content on the left, and tools on the right in an element with `dsTools`. */
@Component({
  selector: 'ds-top-bar',
  imports: [IconButton],
  templateUrl: './top-bar.html',
  styleUrl: './top-bar.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class TopBar {
  readonly menuLabel = input.required<string>();
  readonly menuOpened = output<void>();
}
