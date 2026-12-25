import { Observable } from 'rxjs';
import { CursorPage } from '@alvorpay/shared/models';
import {
  DeliveryStatus,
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

/**
 * The webhook of one application, and what was sent to it.
 *
 * Only admin commands do this today, so there is no HTTP version. The rules are those of the
 * Webhooks module. See docs/frontend/backend-dependencies.md.
 */
export abstract class WebhooksGateway {
  /** Null when the application has no webhook. */
  abstract endpoint(applicationId: string): Observable<WebhookEndpoint | null>;
  /** Answers with the signing secret, which cannot be read again. */
  abstract register(applicationId: string, url: string): Observable<string>;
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
