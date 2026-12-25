import { ChangeDetectionStrategy, Component, input, model } from '@angular/core';
import { ValueControl, provideValueControl } from '../forms/value-control';

/** Text of several lines. */
@Component({
  selector: 'ds-text-area',
  templateUrl: './text-area.html',
  styleUrl: './text-area.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [provideValueControl(() => TextArea)],
})
export class TextArea extends ValueControl<string> {
  override readonly value = model('');
  protected override readonly emptyValue = '';
  readonly rows = input(4);
}
