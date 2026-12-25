import { ChangeDetectionStrategy, Component, inject, input } from '@angular/core';
import { Formatter, I18n, defineTranslations } from '@alvorpay/shared/services';
import { PAYMENT_FIELD_NAMES } from '../payment-field-names';
import { PAYMENT_METHOD_NAMES } from '../payment-method-names';
import { ListedPayment } from '../payments-table/payments-table';

const TEXTS = defineTranslations({
  pt: { noProviderReference: 'Não disponível' },
  en: { noProviderReference: 'Not available' },
});

/** Everything known about a payment, except its amount and status. */
@Component({
  selector: 'pay-payment-facts',
  templateUrl: './payment-facts.html',
  styleUrl: './payment-facts.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PaymentFacts {
  readonly payment = input.required<ListedPayment>();
  private readonly i18n = inject(I18n);
  protected readonly format = inject(Formatter);
  protected readonly text = this.i18n.texts(TEXTS);
  protected readonly names = this.i18n.texts(PAYMENT_FIELD_NAMES);
  protected readonly methodNames = PAYMENT_METHOD_NAMES;
}
