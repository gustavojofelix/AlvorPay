import { Injectable, inject } from '@angular/core';
import { Observable, map } from 'rxjs';
import { PAYMENT_METHODS, PaymentMethod } from '@alvorpay/payments';
import {
  ApplicationResponse,
  ChangeLimitsRequest,
  CreatedResponse,
  CursorPageOfApplicationResponse,
  CursorPageOfMerchantResponse,
  MemberResponse,
  MerchantResponse,
  MerchantSummary as MerchantSummaryDto,
} from '@alvorpay/shared/api-contract';
import { DEFAULT_CURRENCY } from '@alvorpay/shared/constants';
import { CursorPage, Money } from '@alvorpay/shared/models';
import { Api } from '@alvorpay/shared/services';
import { knownValue } from '@alvorpay/shared/utilities';
import { toPage } from '../common/to-page';
import {
  APPLICATION_STATUSES,
  MERCHANT_STATUSES,
  Merchant,
  MerchantApplication,
  MerchantApplicationStatus,
  MerchantMember,
  MerchantStatus,
  MerchantSummary,
  PaymentLimits,
  USER_STATUSES,
  VERIFICATION_STATUSES,
} from './merchant';
import {
  ApplicationQuery,
  MerchantAdministrationGateway,
  MerchantQuery,
} from './merchant-administration-gateway';

@Injectable()
export class HttpMerchantAdministration implements MerchantAdministrationGateway {
  private readonly api = inject(Api);

  merchants(query: MerchantQuery): Observable<CursorPage<Merchant>> {
    return this.api
      .get<CursorPageOfMerchantResponse>('/admin/merchants', query)
      .pipe(map(toPage(toMerchant)));
  }

  merchant(id: string): Observable<Merchant> {
    return this.api.get<MerchantResponse>(pathOf(id)).pipe(map(toMerchant));
  }

  register(name: string): Observable<string> {
    return this.api.post<CreatedResponse>('/admin/merchants', { name }).pipe(map(({ id }) => id));
  }

  changeStatus(id: string, status: MerchantStatus): Observable<void> {
    return this.api.put(`${pathOf(id)}/status`, { status });
  }

  changePaymentMethod(id: string, method: PaymentMethod, isEnabled: boolean): Observable<void> {
    return this.api.put(`${pathOf(id)}/payment-methods/${method}`, { isEnabled });
  }

  changeLimits(id: string, limits: PaymentLimits): Observable<void> {
    const request: ChangeLimitsRequest = {
      minAmount: limits.minAmount?.amount ?? null,
      maxAmount: limits.maxAmount?.amount ?? null,
      dailyAmount: limits.dailyAmount?.amount ?? null,
    };
    return this.api.put(`${pathOf(id)}/limits`, request);
  }

  decideVerification(id: string, isAccepted: boolean, note: string | null): Observable<void> {
    return this.api.put(`${pathOf(id)}/verification`, { isAccepted, note });
  }

  inviteOwner(id: string, person: { name: string; email: string }): Observable<void> {
    return this.api
      .post<CreatedResponse>(`${pathOf(id)}/owners`, person)
      .pipe(map(() => undefined));
  }

  members(id: string): Observable<readonly MerchantMember[]> {
    return this.api.get<readonly MemberResponse[]>(`${pathOf(id)}/members`).pipe(
      map((members) =>
        members.map(({ userId, status, ...rest }) => ({
          ...rest,
          id: userId,
          status: knownValue(USER_STATUSES, status),
        })),
      ),
    );
  }

  applications({
    merchant,
    ...page
  }: ApplicationQuery): Observable<CursorPage<MerchantApplication>> {
    return this.api
      .get<CursorPageOfApplicationResponse>('/admin/applications', {
        merchantId: merchant,
        ...page,
      })
      .pipe(map(toPage(toApplication)));
  }

  registerApplication(merchantId: string, name: string): Observable<string> {
    return this.api
      .post<CreatedResponse>(`${pathOf(merchantId)}/applications`, { name })
      .pipe(map(({ id }) => id));
  }

  changeApplicationStatus(id: string, status: MerchantApplicationStatus): Observable<void> {
    return this.api.put(`/admin/applications/${encodeURIComponent(id)}/status`, { status });
  }
}

function pathOf(id: string): string {
  return `/admin/merchants/${encodeURIComponent(id)}`;
}

const toMethod = (method: string) => knownValue(PAYMENT_METHODS, method);

function toMerchant({ limits, ...dto }: MerchantResponse): Merchant {
  return {
    ...dto,
    status: knownValue(MERCHANT_STATUSES, dto.status),
    verification: knownValue(VERIFICATION_STATUSES, dto.verification),
    paymentMethods: dto.paymentMethods.map(toMethod),
    limits: {
      minAmount: toLimit(limits.minAmount),
      maxAmount: toLimit(limits.maxAmount),
      dailyAmount: toLimit(limits.dailyAmount),
    },
  };
}

/** The contract names no currency for limits, because the platform has only one. */
function toLimit(amount: number | null): Money | null {
  return amount === null ? null : { amount, currency: DEFAULT_CURRENCY };
}

function toApplication({ merchant, ...dto }: ApplicationResponse): MerchantApplication {
  return {
    ...dto,
    merchantId: merchant.id,
    merchantName: merchant.name,
    status: knownValue(APPLICATION_STATUSES, dto.status),
    paymentMethods: dto.paymentMethods.map(toMethod),
  };
}

export function toMerchantSummary({ id, name, status }: MerchantSummaryDto): MerchantSummary {
  return { id, name, status: knownValue(MERCHANT_STATUSES, status) };
}
