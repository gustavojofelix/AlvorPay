import { Injectable, Provider, inject } from '@angular/core';
import { Observable, map } from 'rxjs';
import { PAYMENT_METHODS } from '@alvorpay/payments';
import { ApplicationResponse, CreatedResponse } from '@alvorpay/shared/api-contract';
import { Api } from '@alvorpay/shared/services';
import { knownValue } from '@alvorpay/shared/utilities';
import { APPLICATION_STATUSES, Application, ApplicationStatus } from './application';
import { ApplicationChange, ApplicationsGateway } from './applications-gateway';

@Injectable()
class HttpApplications implements ApplicationsGateway {
  private readonly api = inject(Api);

  list(merchantId: string): Observable<readonly Application[]> {
    return this.api
      .get<readonly ApplicationResponse[]>(pathOf(merchantId))
      .pipe(map((applications) => applications.map(toApplication)));
  }

  create(merchantId: string, name: string): Observable<string> {
    return this.api.post<CreatedResponse>(pathOf(merchantId), { name }).pipe(map(({ id }) => id));
  }

  update(merchantId: string, id: string, change: ApplicationChange): Observable<void> {
    return this.api.put(`${pathOf(merchantId)}/${id}`, change);
  }

  changeStatus(merchantId: string, id: string, status: ApplicationStatus): Observable<void> {
    return this.api.put(`${pathOf(merchantId)}/${id}/status`, { status });
  }
}

function pathOf(merchantId: string): string {
  return `/portal/merchants/${merchantId}/applications`;
}

export function toApplication({ merchant, ...rest }: ApplicationResponse): Application {
  return {
    ...rest,
    merchantId: merchant.id,
    status: knownValue(APPLICATION_STATUSES, rest.status),
    paymentMethods: rest.paymentMethods.map((method) => knownValue(PAYMENT_METHODS, method)),
  };
}

export function provideHttpApplications(): Provider {
  return { provide: ApplicationsGateway, useClass: HttpApplications };
}
