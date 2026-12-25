import { ChangeDetectionStrategy, Component, input, model } from '@angular/core';
import { ValueControl, provideValueControl } from '../forms/value-control';

/** The value is a calendar day as `YYYY-MM-DD`, or empty. The browser supplies the calendar. */
@Component({
  selector: 'ds-date-picker',
  templateUrl: './date-picker.html',
  styleUrl: './date-picker.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [provideValueControl(() => DatePicker)],
})
export class DatePicker extends ValueControl<string> {
  override readonly value = model('');
  protected override readonly emptyValue = '';
  readonly min = input<string>();
  readonly max = input<string>();
}
