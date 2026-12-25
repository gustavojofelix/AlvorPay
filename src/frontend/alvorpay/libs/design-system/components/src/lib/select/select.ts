import { ChangeDetectionStrategy, Component, input, model } from '@angular/core';
import { Icon } from '@alvorpay/design-system/icons';
import { Option } from '../forms/option';
import { ValueControl, provideValueControl } from '../forms/value-control';

/** A native select, so phones show their own picker. */
@Component({
  selector: 'ds-select',
  imports: [Icon],
  templateUrl: './select.html',
  styleUrl: './select.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [provideValueControl(() => Select)],
})
export class Select extends ValueControl<string> {
  override readonly value = model('');
  protected override readonly emptyValue = '';
  readonly options = input.required<readonly Option[]>();
  /** Shown while nothing is chosen. */
  readonly placeholder = input<string>();
  /** Names the control when it is not inside a field. */
  readonly label = input<string>();
}
