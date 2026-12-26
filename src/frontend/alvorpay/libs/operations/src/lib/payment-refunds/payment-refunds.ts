import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';
import { Card } from '@alvorpay/design-system/components';
import { Refund, RefundStatusBadge } from '@alvorpay/payments';
import { Money } from '@alvorpay/shared/models';
import { Formatter, I18n, defineTranslations } from '@alvorpay/shared/services';

const TEXTS = defineTranslations({
  pt: {
    title: 'Reembolsos',
    total: (amount: string) => `${amount} devolvidos ou a caminho`,
    none: 'Este pagamento não tem reembolsos. Só o comerciante os pode pedir.',
    failure: (code: string) => `Motivo registado: ${code}`,
  },
  en: {
    title: 'Refunds',
    total: (amount) => `${amount} given back or on its way`,
    none: 'This payment has no refunds. Only the merchant can ask for them.',
    failure: (code) => `Recorded reason: ${code}`,
  },
});

/** What was given back of one payment. */
@Component({
  selector: 'op-payment-refunds',
  imports: [Card, RefundStatusBadge],
  templateUrl: './payment-refunds.html',
  styleUrl: './payment-refunds.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PaymentRefunds {
  readonly refunds = input.required<readonly Refund[]>();
  readonly refunded = input.required<Money>();
  protected readonly format = inject(Formatter);
  protected readonly text = inject(I18n).texts(TEXTS);
  protected readonly total = computed(() =>
    this.refunds().length > 0 ? this.text().total(this.format.money(this.refunded())) : undefined,
  );
}
