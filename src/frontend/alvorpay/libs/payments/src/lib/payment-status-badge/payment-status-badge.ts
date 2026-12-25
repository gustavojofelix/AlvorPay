import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';
import { Badge, Tone } from '@alvorpay/design-system/components';
import { IconName } from '@alvorpay/design-system/icons';
import { I18n } from '@alvorpay/shared/services';
import { PaymentStatus } from '../payment';
import { PAYMENT_STATUS_NAMES } from './payment-status-names';

const LOOKS: Readonly<Record<PaymentStatus, { tone: Tone; icon: IconName }>> = {
  CREATED: { tone: 'neutral', icon: 'waiting' },
  PENDING: { tone: 'warning', icon: 'waiting' },
  PROCESSING: { tone: 'info', icon: 'refresh' },
  SUCCEEDED: { tone: 'success', icon: 'success' },
  FAILED: { tone: 'danger', icon: 'error' },
  EXPIRED: { tone: 'neutral', icon: 'expired' },
  CANCELLED: { tone: 'neutral', icon: 'cancelled' },
};

@Component({
  selector: 'pay-status-badge',
  imports: [Badge],
  templateUrl: './payment-status-badge.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PaymentStatusBadge {
  readonly status = input.required<PaymentStatus>();
  protected readonly look = computed(() => LOOKS[this.status()]);
  protected readonly names = inject(I18n).texts(PAYMENT_STATUS_NAMES);
}
