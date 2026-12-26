import { Observable } from 'rxjs';
import { CursorPage } from '@alvorpay/shared/models';
import {
  DeliveryStatus,
  WebhookStatus,
  WebhookDelivery,
  WebhookDeliveryDetails,
  WebhookEndpoint,
} from './webhook';

export interface DeliveryQuery {
  readonly applicationId: string;
  readonly limit: number;
  readonly cursor?: string;
  readonly status?: DeliveryStatus;
}

/** The webhook of one application, and what was sent to it. The Webhooks module sets the rules. */
export abstract class WebhooksGateway {
  /** Null when the application has no webhook. */
  abstract endpoint(applicationId: string): Observable<WebhookEndpoint | null>;
  /** Answers with the signing secret, which cannot be read again. */
  abstract register(
    applicationId: string,
    url: string,
    events: readonly string[],
  ): Observable<string>;
  /** Events that are still waiting go to the new address too. */
  abstract changeAddress(applicationId: string, url: string): Observable<void>;
  abstract chooseEvents(applicationId: string, events: readonly string[]): Observable<void>;
  abstract changeStatus(applicationId: string, status: WebhookStatus): Observable<void>;
  /** Answers with a second signing secret. Both sign every request until one is revoked. */
  abstract addSecret(applicationId: string): Observable<string>;
  /** The last active secret cannot be revoked. */
  abstract revokeSecret(applicationId: string, secretId: string): Observable<void>;
  abstract remove(applicationId: string): Observable<void>;
  /** Newest first. */
  abstract deliveries(query: DeliveryQuery): Observable<CursorPage<WebhookDelivery>>;
  abstract delivery(applicationId: string, id: string): Observable<WebhookDeliveryDetails>;
  /** Only for a delivery with the status `DEAD`. */
  abstract sendAgain(applicationId: string, id: string): Observable<void>;
}
