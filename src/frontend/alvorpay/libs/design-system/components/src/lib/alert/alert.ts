import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';
import { Icon, IconName } from '@alvorpay/design-system/icons';
import { Tone } from '../tone';

const ICONS_BY_TONE: Readonly<Record<Tone, IconName>> = {
  neutral: 'info',
  info: 'info',
  success: 'success',
  warning: 'warning',
  danger: 'error',
};

/** A message that stays in the page. Danger is read out at once. */
@Component({
  selector: 'ds-alert',
  imports: [Icon],
  templateUrl: './alert.html',
  styleUrl: './alert.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: { '[class]': 'tone()', '[attr.role]': "tone() === 'danger' ? 'alert' : 'status'" },
})
export class Alert {
  readonly tone = input<Tone>('info');
  readonly heading = input<string>();
  readonly icon = input<IconName>();
  protected readonly shownIcon = computed(() => this.icon() ?? ICONS_BY_TONE[this.tone()]);
}
