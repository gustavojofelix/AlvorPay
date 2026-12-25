import { ChangeDetectionStrategy, Component, booleanAttribute, input, model } from '@angular/core';
import { Option } from '../forms/option';
import { ValueControl, provideValueControl } from '../forms/value-control';

let nextName = 0;

@Component({
  selector: 'ds-radio-group',
  templateUrl: './radio-group.html',
  styleUrl: './radio-group.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [provideValueControl(() => RadioGroup)],
})
export class RadioGroup extends ValueControl<string> {
  override readonly value = model('');
  protected override readonly emptyValue = '';
  readonly legend = input.required<string>();
  readonly options = input.required<readonly Option[]>();
  /** A box around each option, for a choice that is the main thing on the page. */
  readonly boxed = input(false, { transform: booleanAttribute });
  protected readonly name = `ds-radio-${nextName++}`;
}
