import { ChangeDetectionStrategy, Component, input, model } from '@angular/core';
import { Option } from '../forms/option';
import { ValueControl, provideValueControl } from '../forms/value-control';

/** Several choices of a short list. The value keeps the order of the options. */
@Component({
  selector: 'ds-checkbox-group',
  templateUrl: './checkbox-group.html',
  styleUrl: './checkbox-group.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [provideValueControl(() => CheckboxGroup)],
})
export class CheckboxGroup extends ValueControl<readonly string[]> {
  override readonly value = model<readonly string[]>([]);
  protected override readonly emptyValue: readonly string[] = [];
  readonly legend = input.required<string>();
  readonly options = input.required<readonly Option[]>();

  protected toggle(value: string, checked: boolean): void {
    this.change(
      this.options()
        .map((option) => option.value)
        .filter((candidate) => (candidate === value ? checked : this.value().includes(candidate))),
    );
  }
}
