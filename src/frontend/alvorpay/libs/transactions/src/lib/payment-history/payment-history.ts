import { ChangeDetectionStrategy, Component, inject, input } from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import { SessionStore } from '@alvorpay/authentication';
import { Card, Skeleton } from '@alvorpay/design-system/components';
import { PaymentStatusBadge, PaymentsGateway } from '@alvorpay/payments';
import { Formatter, I18n } from '@alvorpay/shared/services';
import { ErrorState } from '@alvorpay/shared/ui';
import { HISTORY_TEXTS } from './texts';

/** Every change of status that the server recorded for one payment, oldest first. */
@Component({
  selector: 'tx-payment-history',
  imports: [Card, ErrorState, PaymentStatusBadge, Skeleton],
  templateUrl: './payment-history.html',
  styleUrl: './payment-history.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PaymentHistory {
  readonly paymentId = input.required<string>();
  /** The history is read again when this changes. */
  readonly updatedAt = input.required<string>();
  private readonly gateway = inject(PaymentsGateway);
  private readonly session = inject(SessionStore);
  protected readonly format = inject(Formatter);
  protected readonly text = inject(I18n).texts(HISTORY_TEXTS);

  protected readonly events = rxResource({
    params: () => {
      const merchantId = this.session.merchant()?.id;
      return merchantId
        ? { merchantId, id: this.paymentId(), updatedAt: this.updatedAt() }
        : undefined;
    },
    stream: ({ params }) => this.gateway.events(params.merchantId, params.id),
  });

  /** The API can add causes, so an unknown one is shown as it is. */
  protected describe(source: string): string {
    const known: Readonly<Record<string, string>> = this.text().sources;
    return Object.hasOwn(known, source) ? known[source] : source;
  }
}
