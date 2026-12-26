import { Injectable, inject } from '@angular/core';
import { Observable, map } from 'rxjs';
import {
  CursorPageOfMonitoredDelivery,
  MonitoredDeliveryDetails as DetailsDto,
  MonitoredDelivery as DeliveryDto,
} from '@alvorpay/shared/api-contract';
import { CursorPage } from '@alvorpay/shared/models';
import { Api } from '@alvorpay/shared/services';
import { knownValue } from '@alvorpay/shared/utilities';
import { toPage } from '../common/to-page';
import { toMerchantSummary } from '../merchants/http-merchant-administration';
import { DeliveriesGateway, DeliveryQuery } from './deliveries-gateway';
import { DELIVERY_STATUSES, MonitoredDelivery, MonitoredDeliveryDetails } from './webhook-delivery';

@Injectable()
export class HttpDeliveries implements DeliveriesGateway {
  private readonly api = inject(Api);

  deliveries({
    merchant,
    webhook,
    payment,
    event,
    ...query
  }: DeliveryQuery): Observable<CursorPage<MonitoredDelivery>> {
    return this.api
      .get<CursorPageOfMonitoredDelivery>('/admin/webhook-deliveries', {
        merchantId: merchant,
        webhookId: webhook,
        paymentId: payment,
        eventType: event,
        ...query,
      })
      .pipe(map(toPage(toDelivery)));
  }

  delivery(id: string): Observable<MonitoredDeliveryDetails> {
    return this.api.get<DetailsDto>(pathOf(id)).pipe(
      map(({ merchant, details: { delivery, ...rest } }) => ({
        ...rest,
        ...toDelivery({ merchant, delivery }),
      })),
    );
  }

  retry(id: string): Observable<void> {
    return this.api.post(`${pathOf(id)}/retry`);
  }
}

function pathOf(id: string): string {
  return `/admin/webhook-deliveries/${encodeURIComponent(id)}`;
}

function toDelivery({ merchant, delivery }: DeliveryDto): MonitoredDelivery {
  return {
    ...delivery,
    merchant: toMerchantSummary(merchant),
    status: knownValue(DELIVERY_STATUSES, delivery.status),
  };
}
