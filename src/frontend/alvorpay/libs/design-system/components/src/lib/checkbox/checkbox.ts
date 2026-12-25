import { ChangeDetectionStrategy, Component, model } from '@angular/core';
import { ValueControl, provideValueControl } from '../forms/value-control';

/** The content is the label. */
@Component({
  selector: 'ds-checkbox',
  templateUrl: './checkbox.html',
  styleUrl: './checkbox.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [provideValueControl(() => Checkbox)],
})
export class Checkbox extends ValueControl<boolean> {
  override readonly value = model(false);
  protected override readonly emptyValue = false;
}
