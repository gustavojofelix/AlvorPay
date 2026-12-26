import { Permission } from './lib/permissions';
import { MerchantAccount, PortalUser, Session, StaffAccess } from './lib/session';

// Only tests and demonstrations import this file.

const EVERY_MERCHANT_PERMISSION: readonly Permission[] = [
  'payments:read',
  'payments:write',
  'refunds:read',
  'refunds:write',
  'checkout:write',
  'applications:read',
  'applications:write',
  'credentials:read',
  'credentials:write',
  'webhooks:read',
  'webhooks:write',
  'reports:read',
  'members:read',
  'members:write',
  'merchant:read',
  'merchant:write',
  'billing:read',
  'audit:read',
];

const EVERY_PLATFORM_PERMISSION: readonly Permission[] = [
  'platform:dashboard:read',
  'platform:merchants:read',
  'platform:merchants:write',
  'platform:payments:read',
  'platform:reviews:write',
  'platform:providers:read',
  'platform:providers:write',
  'platform:webhooks:read',
  'platform:webhooks:write',
  'platform:reconciliation:read',
  'platform:reconciliation:write',
  'platform:billing:read',
  'platform:billing:write',
  'platform:users:read',
  'platform:users:write',
  'platform:audit:read',
];

/** An active merchant whose owner is signed in, unless the changes say otherwise. */
export function merchantAccount(changes: Partial<MerchantAccount> = {}): MerchantAccount {
  return {
    id: 'a',
    name: 'A',
    status: 'ACTIVE',
    role: 'OWNER',
    permissions: EVERY_MERCHANT_PERMISSION,
    ...changes,
  };
}

export function staffAccess(changes: Partial<StaffAccess> = {}): StaffAccess {
  return { role: 'ADMINISTRATOR', permissions: EVERY_PLATFORM_PERMISSION, ...changes };
}

const USER: PortalUser = {
  id: 'u',
  name: 'Ana Macuácua',
  email: 'ana@exemplo.co.mz',
  isEmailVerified: true,
};

/** A member of one merchant, unless the changes say otherwise. */
export function sessionOf(changes: Partial<Session> = {}): Session {
  return { user: USER, staff: null, merchants: [merchantAccount()], ...changes };
}
