import { ChangeDetectionStrategy, Component, input, model } from '@angular/core';
import { ValueControl, provideValueControl } from '../forms/value-control';

@Component({
  selector: 'ds-input',
  templateUrl: './input.html',
  styleUrl: './input.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [provideValueControl(() => Input)],
})
export class Input extends ValueControl<string> {
  override readonly value = model('');
  protected override readonly emptyValue = '';
  readonly type = input<'text' | 'email' | 'tel' | 'url'>('text');
  readonly autocomplete = input<string>();
  readonly placeholder = input('');
}
