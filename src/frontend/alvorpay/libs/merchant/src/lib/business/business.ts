export const VERIFICATION_STATUSES = [
  'NOT_SUBMITTED',
  'SUBMITTED',
  'VERIFIED',
  'REJECTED',
] as const;
/** How far Alvor is with checking who the merchant is. Live payments need a verified merchant. */
export type VerificationStatus = (typeof VERIFICATION_STATUSES)[number];

/** Null for what was not filled in yet. */
export interface BusinessProfile {
  readonly legalName: string | null;
  /** The NUIT, which has nine digits. */
  readonly taxNumber: string | null;
  readonly address: string | null;
  readonly website: string | null;
  readonly contactName: string | null;
  readonly contactEmail: string | null;
  /** With the country code and no plus sign. */
  readonly contactPhone: string | null;
}

export interface Business {
  readonly id: string;
  /** The name that customers see. */
  readonly name: string;
  readonly status: 'ACTIVE' | 'SUSPENDED';
  readonly verification: VerificationStatus;
  /** What Alvor said about its last decision. */
  readonly verificationNote: string | null;
  readonly paymentMethods: readonly string[];
  readonly profile: BusinessProfile;
  /** Whether the profile has everything that a verification needs. */
  readonly isComplete: boolean;
}
