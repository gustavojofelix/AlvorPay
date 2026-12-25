import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { PAYMENT_METHOD_NAMES } from '@alvorpay/payments';
import { Formatter, I18n } from '@alvorpay/shared/services';
import { Checkout } from '../checkout';
import { Outcome } from '../outcome/outcome';
import { SUCCESS_TEXTS } from './texts';

@Component({
  selector: 'chk-success-page',
  imports: [Outcome],
  templateUrl: './success-page.html',
  styleUrl: './success-page.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SuccessPage {
  protected readonly session = inject(Checkout).session;
  protected readonly format = inject(Formatter);
  protected readonly text = inject(I18n).texts(SUCCESS_TEXTS);
  protected readonly methodNames = PAYMENT_METHOD_NAMES;
}
