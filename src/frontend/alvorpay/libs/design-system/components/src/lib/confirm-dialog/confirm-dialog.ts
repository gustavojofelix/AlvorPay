import {
  ChangeDetectionStrategy,
  Component,
  booleanAttribute,
  inject,
  input,
  model,
  output,
} from '@angular/core';
import { I18n } from '@alvorpay/shared/services';
import { Button } from '../button/button';
import { Dialog } from '../dialog/dialog';
import { COMPONENTS_TEXT } from '../text';

/** Asks before an action. The content explains what will happen. The caller closes it after confirming. */
@Component({
  selector: 'ds-confirm-dialog',
  imports: [Button, Dialog],
  templateUrl: './confirm-dialog.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ConfirmDialog {
  readonly open = model(false);
  readonly heading = input.required<string>();
  /** Name the action, such as "Revogar chave", instead of "OK". */
  readonly confirmLabel = input.required<string>();
  readonly destructive = input(false, { transform: booleanAttribute });
  readonly busy = input(false);
  readonly confirmed = output<void>();
  protected readonly text = inject(I18n).texts(COMPONENTS_TEXT);
}
