import { Injectable, Provider } from '@angular/core';
import { Observable, throwError } from 'rxjs';
import { ApiError } from '@alvorpay/shared/models';
import { ApplicationsGateway } from './applications-gateway';

@Injectable()
class UnavailableApplications implements ApplicationsGateway {
  list(): Observable<never> {
    return throwError(() => new ApiError('not-integrated'));
  }
}

/** For production until the backend exists. */
export function provideUnavailableApplications(): Provider {
  return { provide: ApplicationsGateway, useClass: UnavailableApplications };
}
