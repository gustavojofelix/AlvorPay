import { ChangeDetectionStrategy, Component, inject, input } from '@angular/core';
import { ApplicationPicker, ApplicationStore } from '@alvorpay/applications';
import { PageContainer, PageHeader } from '@alvorpay/design-system/layouts';
import { I18n, cursorTrail, resetListOnChange, usePageTitle } from '@alvorpay/shared/services';
import { Deliveries } from '../deliveries/deliveries';
import { Endpoint } from '../endpoint/endpoint';
import { DELIVERY_STATUSES, DeliveryStatus } from '../webhook';
import { WEBHOOKS_TEXTS } from './texts';

@Component({
  selector: 'wh-webhooks-page',
  imports: [ApplicationPicker, Deliveries, Endpoint, PageContainer, PageHeader],
  templateUrl: './webhooks-page.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class WebhooksPage {
  /** From the address. */
  readonly status = input(undefined, {
    transform: (value: string | undefined): DeliveryStatus | undefined =>
      DELIVERY_STATUSES.find((status) => status === value),
  });
  /** From the address. */
  readonly cursor = input([], { transform: cursorTrail });
  protected readonly applicationId = inject(ApplicationStore).selectedId;
  protected readonly text = inject(I18n).texts(WEBHOOKS_TEXTS);

  constructor() {
    usePageTitle(() => this.text().title);
    resetListOnChange(this.applicationId, '/webhooks');
  }
}
