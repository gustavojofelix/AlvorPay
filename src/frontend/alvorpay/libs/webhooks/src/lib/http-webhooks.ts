import { Injectable, Provider, inject } from '@angular/core';
import { Observable, map, switchMap, throwError } from 'rxjs';
import { MerchantPath } from '@alvorpay/authentication';
import {
  CursorPageOfWebhookDeliveryResponse,
  NewSecret,
  WebhookDeliveryDetails as DeliveryDetailsDto,
  WebhookDeliveryResponse,
  WebhookResponse,
} from '@alvorpay/shared/api-contract';
import { ApiError, CursorPage } from '@alvorpay/shared/models';
import { Api } from '@alvorpay/shared/services';
import { knownValue } from '@alvorpay/shared/utilities';
import {
  DELIVERY_STATUSES,
  WEBHOOK_STATUSES,
  WebhookDelivery,
  WebhookDeliveryDetails,
  WebhookEndpoint,
  WebhookStatus,
} from './webhook';
import { DeliveryQuery, WebhooksGateway } from './webhooks-gateway';

/** The API names a webhook by its own ID, so a change looks up the one of the application first. */
@Injectable()
class HttpWebhooks implements WebhooksGateway {
  private readonly api = inject(Api);
  private readonly merchant = inject(MerchantPath);

  endpoint(applicationId: string): Observable<WebhookEndpoint | null> {
    return this.api.get<readonly WebhookResponse[]>(this.merchant.path('/webhooks')).pipe(
      map((webhooks) => {
        const found = webhooks.find((webhook) => webhook.applicationId === applicationId);
        return found ? { ...found, status: knownValue(WEBHOOK_STATUSES, found.status) } : null;
      }),
    );
  }

  register(applicationId: string, url: string, events: readonly string[]): Observable<string> {
    return this.api
      .post<NewSecret>(this.merchant.path('/webhooks'), { applicationId, url, events })
      .pipe(map(({ secret }) => secret));
  }

  changeAddress(applicationId: string, url: string): Observable<void> {
    return this.change(applicationId, (path) => this.api.put(`${path}/address`, { url }));
  }

  chooseEvents(applicationId: string, events: readonly string[]): Observable<void> {
    return this.change(applicationId, (path) => this.api.put(`${path}/events`, { events }));
  }

  changeStatus(applicationId: string, status: WebhookStatus): Observable<void> {
    return this.change(applicationId, (path) => this.api.put(`${path}/status`, { status }));
  }

  addSecret(applicationId: string): Observable<string> {
    return this.change(applicationId, (path) => this.api.post<NewSecret>(`${path}/secrets`)).pipe(
      map(({ secret }) => secret),
    );
  }

  revokeSecret(applicationId: string, secretId: string): Observable<void> {
    return this.change(applicationId, (path) => this.api.delete(`${path}/secrets/${secretId}`));
  }

  remove(applicationId: string): Observable<void> {
    return this.change(applicationId, (path) => this.api.delete(path));
  }

  deliveries(query: DeliveryQuery): Observable<CursorPage<WebhookDelivery>> {
    return this.api
      .get<CursorPageOfWebhookDeliveryResponse>(this.merchant.path('/webhook-deliveries'), query)
      .pipe(map(({ items, nextCursor }) => ({ items: items.map(toDelivery), nextCursor })));
  }

  delivery(_applicationId: string, id: string): Observable<WebhookDeliveryDetails> {
    return this.api
      .get<DeliveryDetailsDto>(this.pathOfDelivery(id))
      .pipe(map(({ delivery, ...rest }) => ({ ...toDelivery(delivery), ...rest })));
  }

  sendAgain(_applicationId: string, id: string): Observable<void> {
    return this.api.post(`${this.pathOfDelivery(id)}/retry`);
  }

  private pathOfDelivery(id: string): string {
    return this.merchant.path(`/webhook-deliveries/${encodeURIComponent(id)}`);
  }

  private change<T>(applicationId: string, send: (path: string) => Observable<T>): Observable<T> {
    return this.endpoint(applicationId).pipe(
      switchMap((endpoint) =>
        endpoint
          ? send(this.merchant.path(`/webhooks/${endpoint.id}`))
          : throwError(() => new ApiError('not-found', 'WEBHOOK_NOT_FOUND')),
      ),
    );
  }
}

export function toDelivery(delivery: WebhookDeliveryResponse) {
  return { ...delivery, status: knownValue(DELIVERY_STATUSES, delivery.status) };
}

export function provideHttpWebhooks(): Provider {
  return { provide: WebhooksGateway, useClass: HttpWebhooks };
}
