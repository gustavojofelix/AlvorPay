import { Injectable, inject } from '@angular/core';
import { Observable, map } from 'rxjs';
import { PAYMENT_METHODS } from '@alvorpay/payments';
import { ProviderResponse } from '@alvorpay/shared/api-contract';
import { Api } from '@alvorpay/shared/services';
import { knownValue } from '@alvorpay/shared/utilities';
import { PROVIDER_HEALTH, PaymentProvider } from './payment-provider';
import { ProvidersGateway } from './providers-gateway';

@Injectable()
export class HttpProviders implements ProvidersGateway {
  private readonly api = inject(Api);

  providers(): Observable<readonly PaymentProvider[]> {
    return this.api
      .get<readonly ProviderResponse[]>('/admin/providers')
      .pipe(map((providers) => providers.map(toProvider)));
  }

  changeAvailability(code: string, isEnabled: boolean, note: string | null): Observable<void> {
    return this.api.put(`/admin/providers/${encodeURIComponent(code)}/availability`, {
      isEnabled,
      note,
    });
  }
}

const toMethod = (method: string) => knownValue(PAYMENT_METHODS, method);

function toProvider(dto: ProviderResponse): PaymentProvider {
  return {
    ...dto,
    plannedMethods: dto.plannedMethods.map(toMethod),
    routedMethods: dto.routedMethods.map(toMethod),
    health: knownValue(PROVIDER_HEALTH, dto.health),
  };
}
