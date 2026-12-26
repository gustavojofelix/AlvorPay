export interface PortalUser {
  readonly id: string;
  readonly name: string;
  readonly email: string;
  readonly isEmailVerified: boolean;
}

/** A merchant that the user belongs to, and what they may do there. */
export interface MerchantAccount {
  readonly id: string;
  readonly name: string;
  readonly status: 'ACTIVE' | 'SUSPENDED';
  readonly role: string;
  /** As the server sends them. It can add permissions that this version does not know. */
  readonly permissions: readonly string[];
}

/** The place of an Alvor employee on the platform. */
export interface StaffAccess {
  readonly role: string;
  readonly permissions: readonly string[];
}

/** Who is signed in. It holds no token, because scripts must never be able to read one. */
export interface Session {
  readonly user: PortalUser;
  /** Null for everyone who is not Alvor staff. */
  readonly staff: StaffAccess | null;
  readonly merchants: readonly MerchantAccount[];
}

/** What is still missing after the password: setting up an authenticator app, or a code from it. */
export type SignInStep = 'SET_UP_AUTHENTICATOR' | 'ENTER_CODE';
