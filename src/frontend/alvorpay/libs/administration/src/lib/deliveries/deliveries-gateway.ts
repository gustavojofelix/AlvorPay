import { Observable } from 'rxjs';
import { CursorPage } from '@alvorpay/shared/models';
import { PageRequest } from '@alvorpay/shared/services';
import { DeliveryStatus, MonitoredDelivery, MonitoredDeliveryDetails } from './webhook-delivery';

export interface DeliveryQuery extends PageRequest {
  /** The ID of a merchant. */
  readonly merchant?: string;
  /** The ID of a webhook. */
  readonly webhook?: string;
  /** The ID of a payment. */
  readonly payment?: string;
  readonly status?: DeliveryStatus;
  readonly event?: string;
}

/** What was sent to the servers of every merchant. */
export abstract class DeliveriesGateway {
  /** Newest first. */
  abstract deliveries(query: DeliveryQuery): Observable<CursorPage<MonitoredDelivery>>;
  abstract delivery(id: string): Observable<MonitoredDeliveryDetails>;
  /** Only for a delivery that was given up. */
  abstract retry(id: string): Observable<void>;
}
