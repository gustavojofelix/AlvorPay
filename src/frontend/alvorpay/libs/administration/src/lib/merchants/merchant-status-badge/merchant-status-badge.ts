import { ChangeDetectionStrategy, Component, inject, input } from '@angular/core';
import { Badge } from '@alvorpay/design-system/components';
import { I18n, defineTranslations } from '@alvorpay/shared/services';
import { MerchantStatus } from '../merchant';

export const MERCHANT_STATUS_NAMES = defineTranslations({
  pt: { ACTIVE: 'Ativo', SUSPENDED: 'Suspenso' },
  en: { ACTIVE: 'Active', SUSPENDED: 'Suspended' },
});

@Component({
  selector: 'adm-merchant-status-badge',
  imports: [Badge],
  templateUrl: './merchant-status-badge.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class MerchantStatusBadge {
  readonly status = input.required<MerchantStatus>();
  protected readonly names = inject(I18n).texts(MERCHANT_STATUS_NAMES);
}
