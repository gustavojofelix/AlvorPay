import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { concatMap, defer, repeat, timer } from 'rxjs';
import { Alert } from '@alvorpay/design-system/components';
import { PAYMENT_METHOD_NAMES } from '@alvorpay/payments';
import { Clock, I18n } from '@alvorpay/shared/services';
import { Checkout } from '../checkout';
import { Outcome } from '../outcome/outcome';
import { STATUS_CHECK_PACE } from '../status-check-pace';
import { PENDING_TEXTS } from './texts';

const LONG_WAIT = 120_000;

/** Asks for the result until there is one. The customer may already have paid, whatever happens here. */
@Component({
  selector: 'chk-pending-page',
  imports: [Alert, Outcome],
  templateUrl: './pending-page.html',
  styleUrl: './pending-page.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PendingPage {
  private readonly checkout = inject(Checkout);
  private readonly clock = inject(Clock);
  protected readonly text = inject(I18n).texts(PENDING_TEXTS);
  protected readonly disconnected = signal(false);
  protected readonly slow = signal(false);
  protected readonly heading = computed(() =>
    this.checkout.session()?.payment?.status === 'PROCESSING'
      ? this.text().processing
      : this.text().sending,
  );
  protected readonly method = computed(() => {
    const method = this.checkout.session()?.payment?.method;
    return method ? PAYMENT_METHOD_NAMES[method] : '';
  });

  constructor() {
    const pace = inject(STATUS_CHECK_PACE);
    const start = this.clock.now().getTime();
    const waited = () => this.clock.now().getTime() - start;
    defer(() => timer(pace(waited())))
      .pipe(
        concatMap(() => this.checkout.refresh()),
        repeat(),
        takeUntilDestroyed(),
      )
      .subscribe((answered) => {
        this.disconnected.set(!answered);
        this.slow.set(waited() >= LONG_WAIT);
      });
  }
}
