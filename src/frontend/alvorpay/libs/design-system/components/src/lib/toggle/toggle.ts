import { ChangeDetectionStrategy, Component, model } from '@angular/core';
import { ValueControl, provideValueControl } from '../forms/value-control';

/** For a setting that takes effect at once. Use a checkbox in a form that is sent later. */
@Component({
  selector: 'ds-toggle',
  templateUrl: './toggle.html',
  styleUrl: './toggle.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [provideValueControl(() => Toggle)],
})
export class Toggle extends ValueControl<boolean> {
  override readonly value = model(false);
  protected override readonly emptyValue = false;
}
