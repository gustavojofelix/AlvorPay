import { Injectable, Provider } from '@angular/core';
import { Observable, throwError } from 'rxjs';
import { ApiError } from '@alvorpay/shared/models';
import { PaymentReportsGateway } from './payment-reports-gateway';
import { PaymentsGateway } from './payments-gateway';

@Injectable()
class UnavailablePayments implements PaymentsGateway, PaymentReportsGateway {
  get(): Observable<never> {
    return notIntegrated();
  }

  list(): Observable<never> {
    return notIntegrated();
  }

  summarise(): Observable<never> {
    return notIntegrated();
  }
}

function notIntegrated(): Observable<never> {
  return throwError(() => new ApiError('not-integrated'));
}

/** For production until the backend exists: the pages say so instead of showing invented figures. */
export function provideUnavailablePayments(): Provider[] {
  return [
    { provide: PaymentsGateway, useClass: UnavailablePayments },
    { provide: PaymentReportsGateway, useClass: UnavailablePayments },
  ];
}
