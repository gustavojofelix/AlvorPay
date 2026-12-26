import { Injectable, inject } from '@angular/core';
import { ApiError } from '@alvorpay/shared/models';
import { SessionStore } from './session-store';

/** The part of the API that belongs to the chosen merchant. The server checks the membership. */
@Injectable({ providedIn: 'root' })
export class MerchantPath {
  private readonly session = inject(SessionStore);

  path(rest: string): string {
    const merchant = this.session.merchant();
    if (!merchant) {
      throw new ApiError('forbidden');
    }
    return `/portal/merchants/${merchant.id}${rest}`;
  }
}
