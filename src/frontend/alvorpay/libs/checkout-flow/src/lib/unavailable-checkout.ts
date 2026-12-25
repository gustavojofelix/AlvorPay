import { Injectable, Provider } from '@angular/core';
import { Observable, throwError } from 'rxjs';
import { ApiError } from '@alvorpay/shared/models';
import { CheckoutGateway } from './checkout-gateway';

const notIntegrated = (): Observable<never> => throwError(() => new ApiError('not-integrated'));

@Injectable()
class UnavailableCheckout implements CheckoutGateway {
  readonly session = notIntegrated;
  readonly pay = notIntegrated;
}

/** For production until the backend exists. */
export function provideUnavailableCheckout(): Provider {
  return { provide: CheckoutGateway, useClass: UnavailableCheckout };
}
