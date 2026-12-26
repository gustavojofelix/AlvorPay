import { UserStatus } from '../merchants/merchant';

export const STAFF_ROLES = ['ADMINISTRATOR', 'OPERATIONS', 'FINANCE', 'SUPPORT'] as const;
export type StaffRole = (typeof STAFF_ROLES)[number];

export interface PortalAccount {
  readonly id: string;
  readonly name: string;
  readonly email: string;
  readonly status: UserStatus;
  /** Null for everyone who is not Alvor staff. */
  readonly staffRole: StaffRole | null;
  readonly hasSecondFactor: boolean;
  readonly createdAt: string;
}

/** What the people with a role may do. The backend fixes it. */
export interface Role {
  /** `STAFF` or `MERCHANT`. */
  readonly kind: string;
  readonly name: string;
  readonly permissions: readonly string[];
}
