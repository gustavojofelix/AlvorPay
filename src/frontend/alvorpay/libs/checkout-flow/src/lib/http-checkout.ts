import { Injectable, Provider, inject } from '@angular/core';
import { Observable, map } from 'rxjs';
import { PAYMENT_METHODS, PAYMENT_STATUSES } from '@alvorpay/payments';
import { PublicCheckoutResponse } from '@alvorpay/shared/api-contract';
import { Api } from '@alvorpay/shared/services';
import { knownValue } from '@alvorpay/shared/utilities';
import { CheckoutGateway, PaymentRequest } from './checkout-gateway';
import { CheckoutSession } from './checkout-session';

@Injectable()
class HttpCheckout implements CheckoutGateway {
  private readonly api = inject(Api);

  session(sessionId: string): Observable<CheckoutSession> {
    return this.api.get<PublicCheckoutResponse>(pathOf(sessionId)).pipe(map(toSession));
  }

  pay(
    sessionId: string,
    request: PaymentRequest,
    idempotencyKey: string,
  ): Observable<CheckoutSession> {
    return this.api
      .post<PublicCheckoutResponse>(`${pathOf(sessionId)}/payments`, request, idempotencyKey)
      .pipe(map(toSession));
  }
}

function pathOf(sessionId: string): string {
  return `/checkout/sessions/${encodeURIComponent(sessionId)}`;
}

function toSession({ methods, payment, ...session }: PublicCheckoutResponse): CheckoutSession {
  return {
    ...session,
    methods: methods.map((method) => knownValue(PAYMENT_METHODS, method)),
    payment: payment && {
      ...payment,
      method: knownValue(PAYMENT_METHODS, payment.method),
      status: knownValue(PAYMENT_STATUSES, payment.status),
    },
  };
}

export function provideHttpCheckout(): Provider {
  return { provide: CheckoutGateway, useClass: HttpCheckout };
}
