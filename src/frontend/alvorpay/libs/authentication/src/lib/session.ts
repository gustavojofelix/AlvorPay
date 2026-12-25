export interface PortalUser {
  readonly id: string;
  readonly name: string;
  readonly email: string;
}

/** A merchant that the user belongs to. */
export interface MerchantAccount {
  readonly id: string;
  readonly name: string;
  readonly status: 'ACTIVE' | 'SUSPENDED';
}

/** Who is signed in. It holds no token, because scripts must never be able to read one. */
export interface Session {
  readonly user: PortalUser;
  readonly merchants: readonly MerchantAccount[];
}
