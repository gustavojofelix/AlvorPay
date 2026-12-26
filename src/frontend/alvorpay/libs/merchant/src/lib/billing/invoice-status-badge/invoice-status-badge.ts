import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';
import { Badge, Tone } from '@alvorpay/design-system/components';
import { IconName } from '@alvorpay/design-system/icons';
import { I18n, defineTranslations } from '@alvorpay/shared/services';
import { InvoiceStatus } from '../invoice';

const NAMES = defineTranslations({
  pt: { ISSUED: 'Por pagar', PAID: 'Paga', VOID: 'Anulada' },
  en: { ISSUED: 'Unpaid', PAID: 'Paid', VOID: 'Cancelled' },
});

const LOOKS: Readonly<Record<InvoiceStatus, { tone: Tone; icon: IconName }>> = {
  ISSUED: { tone: 'warning', icon: 'waiting' },
  PAID: { tone: 'success', icon: 'success' },
  VOID: { tone: 'neutral', icon: 'cancelled' },
};

@Component({
  selector: 'mc-invoice-status-badge',
  imports: [Badge],
  templateUrl: './invoice-status-badge.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class InvoiceStatusBadge {
  readonly status = input.required<InvoiceStatus>();
  protected readonly look = computed(() => LOOKS[this.status()]);
  protected readonly names = inject(I18n).texts(NAMES);
}
