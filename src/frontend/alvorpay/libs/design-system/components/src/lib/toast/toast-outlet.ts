import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { I18n } from '@alvorpay/shared/services';
import { Alert } from '../alert/alert';
import { IconButton } from '../icon-button/icon-button';
import { COMPONENTS_TEXT } from '../text';
import { Toaster } from './toaster';

/** Shows the toasts. Each application has one, in its root component. */
@Component({
  selector: 'ds-toast-outlet',
  imports: [Alert, IconButton],
  templateUrl: './toast-outlet.html',
  styleUrl: './toast-outlet.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ToastOutlet {
  protected readonly toaster = inject(Toaster);
  protected readonly text = inject(I18n).texts(COMPONENTS_TEXT);
}
