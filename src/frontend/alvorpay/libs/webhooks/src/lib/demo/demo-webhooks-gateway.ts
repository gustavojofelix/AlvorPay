import { Injectable, InjectionToken, inject } from '@angular/core';
import { Observable, defer, delay, of } from 'rxjs';
import { ApiError, CursorPage } from '@alvorpay/shared/models';
import { Clock } from '@alvorpay/shared/services';
import {
  MAX_ACTIVE_SECRETS,
  WEBHOOK_EVENTS,
  WebhookDelivery,
  WebhookDeliveryDetails,
  WebhookEndpoint,
  WebhookStatus,
} from '../webhook';
import { isAcceptableAddress } from '../webhook-address';
import { DeliveryQuery, WebhooksGateway } from '../webhooks-gateway';
import { demoDeliveries } from './demo-deliveries';

export const DEMO_WEBHOOKS_DELAY = new InjectionToken<number>('DEMO_WEBHOOKS_DELAY');

interface State {
  endpoint: WebhookEndpoint | null;
  deliveries: WebhookDeliveryDetails[];
}

/** Follows the rules of the Webhooks module. Changes last until the page is reloaded. */
@Injectable()
export class DemoWebhooksGateway implements WebhooksGateway {
  private readonly clock = inject(Clock);
  private readonly delay = inject(DEMO_WEBHOOKS_DELAY);
  private readonly states = new Map<string, State>();
  private created = 0;

  endpoint(applicationId: string): Observable<WebhookEndpoint | null> {
    return this.answer(() => this.stateOf(applicationId).endpoint);
  }

  register(applicationId: string, url: string, events: readonly string[]): Observable<string> {
    return this.answer(() => {
      const state = this.stateOf(applicationId);
      if (state.endpoint) {
        throw new ApiError('conflict', 'WEBHOOK_ALREADY_REGISTERED');
      }
      if (!isAcceptableAddress(url)) {
        throw new ApiError('invalid', 'INVALID_WEBHOOK_URL');
      }
      const { secret, value } = this.newSecret();
      state.endpoint = {
        id: `webhook-${secret.id}`,
        url: new URL(url).href,
        status: 'ACTIVE',
        events,
        createdAt: secret.createdAt,
        secrets: [secret],
      };
      return value;
    });
  }

  changeAddress(applicationId: string, url: string): Observable<void> {
    return this.change(applicationId, () => {
      if (!isAcceptableAddress(url)) {
        throw new ApiError('invalid', 'INVALID_WEBHOOK_URL');
      }
      return { url: new URL(url).href };
    });
  }

  chooseEvents(applicationId: string, events: readonly string[]): Observable<void> {
    return this.change(applicationId, () => ({ events }));
  }

  changeStatus(applicationId: string, status: WebhookStatus): Observable<void> {
    return this.change(applicationId, () => ({ status }));
  }

  addSecret(applicationId: string): Observable<string> {
    return this.answer(() => {
      const { state, endpoint } = this.active(applicationId);
      if (endpoint.secrets.length >= MAX_ACTIVE_SECRETS) {
        throw new ApiError('invalid', 'TOO_MANY_WEBHOOK_SECRETS');
      }
      const { secret, value } = this.newSecret();
      state.endpoint = { ...endpoint, secrets: [...endpoint.secrets, secret] };
      return value;
    });
  }

  revokeSecret(applicationId: string, secretId: string): Observable<void> {
    return this.answer(() => {
      const { state, endpoint } = this.active(applicationId);
      if (endpoint.secrets.length === 1) {
        throw new ApiError('invalid', 'LAST_WEBHOOK_SECRET');
      }
      const secrets = endpoint.secrets.filter((secret) => secret.id !== secretId);
      state.endpoint = { ...endpoint, secrets };
    });
  }

  remove(applicationId: string): Observable<void> {
    return this.answer(() => {
      const { state } = this.active(applicationId);
      state.endpoint = null;
      state.deliveries = state.deliveries.map((delivery) =>
        delivery.status === 'PENDING'
          ? { ...delivery, status: 'CANCELLED', nextAttemptAt: null }
          : delivery,
      );
    });
  }

  deliveries(query: DeliveryQuery): Observable<CursorPage<WebhookDelivery>> {
    return this.answer(() => {
      const { cursor, limit, status } = query;
      const found = this.stateOf(query.applicationId).deliveries.filter(
        (delivery) => (!cursor || delivery.id < cursor) && (!status || delivery.status === status),
      );
      const items = found.slice(0, limit);
      return { items, nextCursor: found.length > limit ? items[items.length - 1].id : null };
    });
  }

  delivery(applicationId: string, id: string): Observable<WebhookDeliveryDetails> {
    return this.answer(() => this.find(applicationId, id));
  }

  /** The server of the merchant is taken to work again. */
  sendAgain(applicationId: string, id: string): Observable<void> {
    return this.answer(() => {
      const delivery = this.find(applicationId, id);
      if (delivery.status !== 'DEAD') {
        throw new ApiError('invalid', 'DELIVERY_NOT_DEAD');
      }
      const state = this.stateOf(applicationId);
      const attempt = {
        id: `${id}-again`,
        startedAt: this.clock.now().toISOString(),
        durationMilliseconds: 148,
        responseStatus: 204,
        responseBody: null,
        error: null,
      };
      state.deliveries = state.deliveries.map((candidate) =>
        candidate.id === id
          ? {
              ...delivery,
              status: 'DELIVERED',
              attemptCount: 1,
              attempts: [...delivery.attempts, attempt],
            }
          : candidate,
      );
    });
  }

  private change(applicationId: string, create: () => Partial<WebhookEndpoint>): Observable<void> {
    return this.answer(() => {
      const { state, endpoint } = this.active(applicationId);
      state.endpoint = { ...endpoint, ...create() };
    });
  }

  private find(applicationId: string, id: string): WebhookDeliveryDetails {
    const delivery = this.stateOf(applicationId).deliveries.find((item) => item.id === id);
    if (!delivery) {
      throw new ApiError('not-found', 'DELIVERY_NOT_FOUND');
    }
    return delivery;
  }

  private active(applicationId: string): { state: State; endpoint: WebhookEndpoint } {
    const state = this.stateOf(applicationId);
    if (!state.endpoint) {
      throw new ApiError('not-found', 'WEBHOOK_NOT_FOUND');
    }
    return { state, endpoint: state.endpoint };
  }

  /** The first application of a merchant has a webhook. The others start without one. */
  private stateOf(applicationId: string): State {
    let state = this.states.get(applicationId);
    if (!state) {
      const today = Date.parse(`${this.clock.today()}T00:00:00+02:00`);
      const url = 'https://loja.example/webhooks/alvorpay';
      const createdAt = new Date(today - 40 * 86_400_000).toISOString();
      state = applicationId.endsWith('1')
        ? {
            endpoint: {
              id: 'webhook-1',
              url,
              status: 'ACTIVE',
              events: WEBHOOK_EVENTS,
              createdAt,
              secrets: [{ id: 'secret-1', createdAt }],
            },
            deliveries: demoDeliveries(url, today, this.clock.now().getTime()),
          }
        : { endpoint: null, deliveries: [] };
      this.states.set(applicationId, state);
    }
    return state;
  }

  private newSecret() {
    const number = ++this.created;
    return {
      secret: { id: `new-secret-${number}`, createdAt: this.clock.now().toISOString() },
      value: `whsec_DEMO-isto-nao-e-um-segredo-real-${number}`,
    };
  }

  private answer<T>(create: () => T): Observable<T> {
    const answer = defer(() => of(create()));
    return this.delay > 0 ? answer.pipe(delay(this.delay)) : answer;
  }
}
