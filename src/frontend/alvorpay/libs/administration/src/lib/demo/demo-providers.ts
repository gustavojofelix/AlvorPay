import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { PAYMENT_METHODS, PaymentMethod } from '@alvorpay/payments';
import { ApiError } from '@alvorpay/shared/models';
import { MOCK_PROVIDER, PaymentProvider } from '../providers/payment-provider';
import { ProvidersGateway } from '../providers/providers-gateway';
import { DemoAdministration } from './demo-administration';

/** The mock provider handles only these in the demonstration. */
export const DEMO_ROUTED_METHODS: readonly PaymentMethod[] = ['MPESA', 'EMOLA'];

function planned(code: string, name: string, methods: readonly PaymentMethod[]): PaymentProvider {
  return {
    code,
    name,
    readiness: 'NOT_IMPLEMENTED',
    note: 'The contract, documentation and credentials are missing.',
    isConfigured: false,
    isEnabled: false,
    disabledReason: null,
    plannedMethods: methods,
    routedMethods: [],
    capabilities: null,
    health: 'UNKNOWN',
    lastAnswerAt: null,
    lastFaultAt: null,
  };
}

@Injectable()
export class DemoProviders implements ProvidersGateway {
  private readonly administration = inject(DemoAdministration);
  private all: readonly PaymentProvider[] = [
    {
      code: MOCK_PROVIDER,
      name: 'Mock provider',
      readiness: 'SIMULATION_ONLY',
      note: 'It imitates a provider and moves no money.',
      isConfigured: true,
      isEnabled: true,
      disabledReason: null,
      plannedMethods: PAYMENT_METHODS,
      routedMethods: DEMO_ROUTED_METHODS,
      capabilities: {
        statusQuery: true,
        cancellation: true,
        fullRefund: true,
        partialRefund: true,
        callbacks: true,
        statements: true,
      },
      health: 'HEALTHY',
      lastAnswerAt: null,
      lastFaultAt: null,
    },
    planned('MPESA', 'M-Pesa', ['MPESA']),
    planned('EMOLA', 'e-Mola', ['EMOLA']),
    planned('CARDS', 'Card acquirer', ['VISA', 'MASTERCARD']),
  ];

  providers(): Observable<readonly PaymentProvider[]> {
    return this.administration.answer(() => this.all);
  }

  changeAvailability(code: string, isEnabled: boolean, note: string | null): Observable<void> {
    return this.administration.answer(() => {
      if (!this.all.some((provider) => provider.code === code && provider.isConfigured)) {
        throw new ApiError('not-found', 'PROVIDER_NOT_FOUND');
      }
      this.all = this.all.map((provider) =>
        provider.code === code
          ? { ...provider, isEnabled, disabledReason: isEnabled ? null : note }
          : provider,
      );
      const action = isEnabled ? 'provider.enabled' : 'provider.disabled';
      this.administration.record(action, 'provider', code, null, { code });
    });
  }
}
