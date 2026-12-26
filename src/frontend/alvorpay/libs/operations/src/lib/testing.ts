import { Provider } from '@angular/core';
import { of } from 'rxjs';
import { MonitoredPayment, MonitoredPaymentDetails, OpenReview } from '@alvorpay/administration';
import { AuthenticationGateway, Permission } from '@alvorpay/authentication';
import { sessionOf, staffAccess } from '@alvorpay/authentication/testing';

// Only tests import this file.

export const PAYMENT: MonitoredPayment = {
  id: 'p1',
  merchantReference: 'FT-1042',
  amount: { amount: 125_050, currency: 'MZN' },
  method: 'MPESA',
  status: 'EXPIRED',
  failureReason: null,
  providerReference: null,
  customerPhoneNumber: '*********567',
  createdAt: '2026-03-18T09:30:00Z',
  updatedAt: '2026-03-18T09:31:00Z',
  merchantId: 'm1',
  merchantName: 'Loja A',
};

export const REVIEW: OpenReview = {
  id: 'r1',
  reason: 'CONTRADICTS_FINAL_STATUS',
  details: 'The payment is Expired, but the provider reported Succeeded.',
  openedAt: '2026-03-18T10:30:00Z',
  closedAt: null,
  resolution: null,
  payment: PAYMENT,
};

export const PAYMENT_DETAILS: MonitoredPaymentDetails = {
  ...PAYMENT,
  description: null,
  customerName: null,
  customerEmail: null,
  expiresAt: null,
  settlementStatus: 'NOT_DUE',
  refunded: { amount: 0, currency: 'MZN' },
  cancelRequestedAt: null,
  provider: 'MOCK',
  reviews: [REVIEW],
  events: [],
  refunds: [],
};

/** The session of someone from Alvor who may do only this. Without a list, everything. */
export function signedInStaff(permissions?: readonly Permission[]): Provider {
  const staff = permissions ? staffAccess({ permissions }) : staffAccess();
  return {
    provide: AuthenticationGateway,
    useValue: { signIn: () => of(sessionOf({ staff, merchants: [] })) },
  };
}
