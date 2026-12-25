import { PaymentMethod } from '@alvorpay/payments';

export const MERCHANT_STATUSES = ['ACTIVE', 'SUSPENDED'] as const;
/** A suspended merchant cannot start payments. Existing ones stay visible and may still complete. */
export type MerchantStatus = (typeof MERCHANT_STATUSES)[number];

export const MAX_NAME_LENGTH = 200;

export interface Merchant {
  readonly id: string;
  readonly name: string;
  readonly status: MerchantStatus;
  /** Those allowed for new payments. None until staff enable them. */
  readonly paymentMethods: readonly PaymentMethod[];
  readonly createdAt: string;
  readonly updatedAt: string;
}

/** A system of a merchant that uses the API. */
export interface MerchantApplication {
  readonly id: string;
  readonly merchantId: string;
  readonly merchantName: string;
  readonly name: string;
  /** At most two. The keys themselves belong to the merchant and are never here. */
  readonly activeKeys: number;
  readonly createdAt: string;
}
