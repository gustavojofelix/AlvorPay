import { ChangeDetectionStrategy, Component, computed, inject } from '@angular/core';
import { Button } from '@alvorpay/design-system/components';
import { I18n } from '@alvorpay/shared/services';
import { Checkout } from '../checkout';
import { Outcome } from '../outcome/outcome';
import { FAILED_TEXTS } from './texts';

@Component({
  selector: 'chk-failed-page',
  imports: [Button, Outcome],
  templateUrl: './failed-page.html',
  styleUrl: './failed-page.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class FailedPage {
  protected readonly checkout = inject(Checkout);
  protected readonly text = inject(I18n).texts(FAILED_TEXTS);
  /** The server may send a reason that this version does not know. */
  protected readonly reason = computed(() => {
    const payment = this.checkout.session()?.payment;
    const reasons: Readonly<Record<string, string>> = this.text().reasons;
    const reason = payment?.status === 'FAILED' ? payment.failureReason : payment?.status;
    return reasons[reason ?? ''] ?? this.text().otherReason;
  });
}
