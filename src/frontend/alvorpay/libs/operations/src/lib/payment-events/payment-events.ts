import { ChangeDetectionStrategy, Component, inject, input } from '@angular/core';
import { describeCode } from '@alvorpay/administration';
import { Card } from '@alvorpay/design-system/components';
import { PaymentEvent, PaymentStatusBadge } from '@alvorpay/payments';
import { Formatter, I18n, defineTranslations } from '@alvorpay/shared/services';

const TEXTS = defineTranslations({
  pt: {
    title: 'Histórico',
    none: 'Sem registos',
    sources: {
      API: 'Pedido recebido',
      SUBMISSION: 'Envio ao operador',
      STATUS_CHECK: 'Consulta ao operador',
      CALLBACK: 'Aviso do operador',
      TIME_LIMIT: 'Prazo terminado',
      CANCELLATION: 'Cancelamento',
    },
  },
  en: {
    title: 'History',
    none: 'Nothing recorded',
    sources: {
      API: 'Request received',
      SUBMISSION: 'Sent to the provider',
      STATUS_CHECK: 'Asked the provider',
      CALLBACK: 'Notice from the provider',
      TIME_LIMIT: 'Time limit reached',
      CANCELLATION: 'Cancellation',
    },
  },
});

/** Every change of status of one payment, oldest first. */
@Component({
  selector: 'op-payment-events',
  imports: [Card, PaymentStatusBadge],
  templateUrl: './payment-events.html',
  styleUrl: './payment-events.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PaymentEvents {
  readonly events = input.required<readonly PaymentEvent[]>();
  protected readonly format = inject(Formatter);
  protected readonly text = inject(I18n).texts(TEXTS);

  protected describe(source: string): string {
    return describeCode(source, this.text().sources);
  }
}
