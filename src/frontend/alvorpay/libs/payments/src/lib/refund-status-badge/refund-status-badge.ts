import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';
import { Badge, Tone } from '@alvorpay/design-system/components';
import { IconName } from '@alvorpay/design-system/icons';
import { I18n, defineTranslations } from '@alvorpay/shared/services';
import { RefundStatus } from '../refund';

export const REFUND_STATUS_NAMES = defineTranslations({
  pt: {
    PENDING: 'Pendente',
    PROCESSING: 'Em processamento',
    SUCCEEDED: 'Reembolsado',
    FAILED: 'Falhado',
  },
  en: {
    PENDING: 'Pending',
    PROCESSING: 'Processing',
    SUCCEEDED: 'Refunded',
    FAILED: 'Failed',
  },
});

const LOOKS: Readonly<Record<RefundStatus, { tone: Tone; icon: IconName }>> = {
  PENDING: { tone: 'warning', icon: 'waiting' },
  PROCESSING: { tone: 'info', icon: 'refresh' },
  SUCCEEDED: { tone: 'success', icon: 'success' },
  FAILED: { tone: 'danger', icon: 'error' },
};

@Component({
  selector: 'pay-refund-status-badge',
  imports: [Badge],
  templateUrl: './refund-status-badge.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class RefundStatusBadge {
  readonly status = input.required<RefundStatus>();
  protected readonly look = computed(() => LOOKS[this.status()]);
  protected readonly names = inject(I18n).texts(REFUND_STATUS_NAMES);
}
