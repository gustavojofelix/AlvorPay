import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { Icon, IconName } from '@alvorpay/design-system/icons';

@Component({
  // eslint-disable-next-line @angular-eslint/component-selector
  selector: 'button[dsIconButton]',
  imports: [Icon],
  templateUrl: './icon-button.html',
  styleUrl: './icon-button.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: { '[attr.aria-label]': 'label()', '[attr.title]': 'label()' },
})
export class IconButton {
  readonly icon = input.required<IconName>();
  /** What the button does. It is the only text a screen reader gets. */
  readonly label = input.required<string>();
}
