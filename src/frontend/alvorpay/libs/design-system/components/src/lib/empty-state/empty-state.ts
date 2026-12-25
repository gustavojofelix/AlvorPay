import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { Icon, IconName } from '@alvorpay/design-system/icons';

/** Explains why there is nothing here. The content can offer a next step. */
@Component({
  selector: 'ds-empty-state',
  imports: [Icon],
  templateUrl: './empty-state.html',
  styleUrl: './empty-state.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class EmptyState {
  readonly icon = input<IconName>('empty');
  readonly heading = input.required<string>();
  readonly description = input<string>();
}
