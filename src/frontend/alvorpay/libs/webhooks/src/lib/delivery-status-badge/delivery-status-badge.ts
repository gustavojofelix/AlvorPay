import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';
import { Badge, Tone } from '@alvorpay/design-system/components';
import { IconName } from '@alvorpay/design-system/icons';
import { I18n, defineTranslations } from '@alvorpay/shared/services';
import { DeliveryStatus } from '../webhook';

export const DELIVERY_STATUS_NAMES = defineTranslations({
  pt: { PENDING: 'A tentar', DELIVERED: 'Entregue', DEAD: 'Não entregue', CANCELLED: 'Cancelada' },
  en: {
    PENDING: 'Trying',
    DELIVERED: 'Delivered',
    DEAD: 'Not delivered',
    CANCELLED: 'Cancelled',
  },
});

const LOOKS: Readonly<Record<DeliveryStatus, { tone: Tone; icon: IconName }>> = {
  PENDING: { tone: 'warning', icon: 'waiting' },
  DELIVERED: { tone: 'success', icon: 'success' },
  DEAD: { tone: 'danger', icon: 'error' },
  CANCELLED: { tone: 'neutral', icon: 'cancelled' },
};

@Component({
  selector: 'wh-delivery-status-badge',
  imports: [Badge],
  templateUrl: './delivery-status-badge.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class DeliveryStatusBadge {
  readonly status = input.required<DeliveryStatus>();
  protected readonly look = computed(() => LOOKS[this.status()]);
  protected readonly names = inject(I18n).texts(DELIVERY_STATUS_NAMES);
}
