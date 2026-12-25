import { ChangeDetectionStrategy, Component, inject, input, model, signal } from '@angular/core';
import { I18n } from '@alvorpay/shared/services';
import { ValueControl, provideValueControl } from '../forms/value-control';
import { IconButton } from '../icon-button/icon-button';
import { COMPONENTS_TEXT } from '../text';

@Component({
  selector: 'ds-password-input',
  imports: [IconButton],
  templateUrl: './password-input.html',
  styleUrl: './password-input.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [provideValueControl(() => PasswordInput)],
})
export class PasswordInput extends ValueControl<string> {
  override readonly value = model('');
  protected override readonly emptyValue = '';
  /** Tells password managers whether to fill in or to suggest a password. */
  readonly autocomplete = input.required<'current-password' | 'new-password'>();
  protected readonly visible = signal(false);
  protected readonly text = inject(I18n).texts(COMPONENTS_TEXT);
}
