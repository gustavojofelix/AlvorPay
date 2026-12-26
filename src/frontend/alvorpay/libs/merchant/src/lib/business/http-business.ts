import { Injectable, inject } from '@angular/core';
import { Observable, map } from 'rxjs';
import { MerchantResponse } from '@alvorpay/shared/api-contract';
import { Api } from '@alvorpay/shared/services';
import { knownValue } from '@alvorpay/shared/utilities';
import { Business, VERIFICATION_STATUSES } from './business';
import { BusinessChange, BusinessGateway } from './business-gateway';

@Injectable()
export class HttpBusiness implements BusinessGateway {
  private readonly api = inject(Api);

  get(merchantId: string): Observable<Business> {
    return this.api.get<MerchantResponse>(pathOf(merchantId)).pipe(map(toBusiness));
  }

  update(merchantId: string, change: BusinessChange): Observable<void> {
    return this.api.put(pathOf(merchantId), change);
  }

  requestVerification(merchantId: string): Observable<void> {
    return this.api.post(`${pathOf(merchantId)}/verification-requests`);
  }
}

function pathOf(merchantId: string): string {
  return `/portal/merchants/${merchantId}`;
}

function toBusiness({ profile, ...merchant }: MerchantResponse): Business {
  return {
    id: merchant.id,
    name: merchant.name,
    status: knownValue(['ACTIVE', 'SUSPENDED'] as const, merchant.status),
    verification: knownValue(VERIFICATION_STATUSES, merchant.verification),
    verificationNote: merchant.verificationNote,
    paymentMethods: merchant.paymentMethods,
    profile: {
      legalName: profile.legalName ?? null,
      taxNumber: profile.taxNumber ?? null,
      address: profile.address ?? null,
      website: profile.website ?? null,
      contactName: profile.contactName ?? null,
      contactEmail: profile.contactEmail ?? null,
      contactPhone: profile.contactPhone ?? null,
    },
    isComplete: profile.isComplete ?? false,
  };
}
