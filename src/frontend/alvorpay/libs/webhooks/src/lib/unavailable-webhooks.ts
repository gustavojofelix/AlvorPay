import { Injectable, Provider } from '@angular/core';
import { Observable, throwError } from 'rxjs';
import { ApiError } from '@alvorpay/shared/models';
import { WebhooksGateway } from './webhooks-gateway';

const notIntegrated = (): Observable<never> => throwError(() => new ApiError('not-integrated'));

@Injectable()
class UnavailableWebhooks implements WebhooksGateway {
  readonly endpoint = notIntegrated;
  readonly register = notIntegrated;
  readonly addSecret = notIntegrated;
  readonly revokeSecret = notIntegrated;
  readonly remove = notIntegrated;
  readonly deliveries = notIntegrated;
  readonly delivery = notIntegrated;
  readonly sendAgain = notIntegrated;
}

/** For production until the backend exists. */
export function provideUnavailableWebhooks(): Provider {
  return { provide: WebhooksGateway, useClass: UnavailableWebhooks };
}
