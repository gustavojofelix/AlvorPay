import { PaymentMethod } from '@alvorpay/payments';
import { Money } from '@alvorpay/shared/models';

export const MERCHANT_STATUSES = ['ACTIVE', 'SUSPENDED'] as const;
/** A suspended merchant cannot start payments. Existing ones stay visible and may still complete. */
export type MerchantStatus = (typeof MERCHANT_STATUSES)[number];

export const VERIFICATION_STATUSES = [
  'NOT_SUBMITTED',
  'SUBMITTED',
  'VERIFIED',
  'REJECTED',
] as const;
/** Whether staff checked who the merchant is. The merchant asks for it. */
export type VerificationStatus = (typeof VERIFICATION_STATUSES)[number];

export const APPLICATION_STATUSES = ['ACTIVE', 'DISABLED'] as const;
export type MerchantApplicationStatus = (typeof APPLICATION_STATUSES)[number];

export const MAX_NAME_LENGTH = 200;
export const MAX_VERIFICATION_NOTE_LENGTH = 1000;

/** What the merchant says about itself. Staff can only read it. */
export interface MerchantProfile {
  readonly legalName: string | null;
  readonly taxNumber: string | null;
  readonly address: string | null;
  readonly website: string | null;
  readonly contactName: string | null;
  readonly contactEmail: string | null;
  readonly contactPhone: string | null;
  readonly isComplete: boolean;
}

/** Null means that there is no such limit. */
export interface PaymentLimits {
  readonly minAmount: Money | null;
  readonly maxAmount: Money | null;
  readonly dailyAmount: Money | null;
}

export interface Merchant {
  readonly id: string;
  readonly name: string;
  readonly status: MerchantStatus;
  readonly verification: VerificationStatus;
  /** Why the verification was rejected. The merchant sees it too. */
  readonly verificationNote: string | null;
  /** Those allowed for new payments. None until staff enable them. */
  readonly paymentMethods: readonly PaymentMethod[];
  readonly currencies: readonly string[];
  readonly profile: MerchantProfile;
  readonly limits: PaymentLimits;
  readonly createdAt: string;
  readonly updatedAt: string;
}

/** Enough to name a merchant. */
export interface MerchantSummary {
  readonly id: string;
  readonly name: string;
  readonly status: MerchantStatus;
}

/** A system of a merchant that uses the API. */
export interface MerchantApplication {
  readonly id: string;
  readonly merchantId: string;
  readonly merchantName: string;
  readonly name: string;
  readonly description: string | null;
  readonly status: MerchantApplicationStatus;
  /** Those that the application narrows itself to. None means every method of the merchant. */
  readonly paymentMethods: readonly PaymentMethod[];
  /** At most two. The keys themselves belong to the merchant and are never here. */
  readonly activeKeys: number;
  readonly createdAt: string;
}

/** Someone who works for a merchant. The merchant manages them. */
export interface MerchantMember {
  readonly id: string;
  readonly name: string;
  readonly email: string;
  /** Such as `OWNER`. The backend can add roles. */
  readonly role: string;
  readonly status: UserStatus;
  readonly addedAt: string;
}

export const USER_STATUSES = ['INVITED', 'ACTIVE', 'DISABLED'] as const;
export type UserStatus = (typeof USER_STATUSES)[number];
