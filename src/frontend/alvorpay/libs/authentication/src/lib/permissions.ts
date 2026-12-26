/** What a member may do for one merchant. The backend lists them per role in `GET /admin/roles`. */
export type MerchantPermission =
  | 'payments:read'
  | 'payments:write'
  | 'refunds:read'
  | 'refunds:write'
  | 'checkout:write'
  | 'applications:read'
  | 'applications:write'
  | 'credentials:read'
  | 'credentials:write'
  | 'webhooks:read'
  | 'webhooks:write'
  | 'reports:read'
  | 'members:read'
  | 'members:write'
  | 'merchant:read'
  | 'merchant:write'
  | 'billing:read'
  | 'audit:read';

/** What Alvor staff may do. */
export type PlatformPermission =
  | 'platform:dashboard:read'
  | 'platform:merchants:read'
  | 'platform:merchants:write'
  | 'platform:payments:read'
  | 'platform:reviews:write'
  | 'platform:providers:read'
  | 'platform:providers:write'
  | 'platform:webhooks:read'
  | 'platform:webhooks:write'
  | 'platform:reconciliation:read'
  | 'platform:reconciliation:write'
  | 'platform:billing:read'
  | 'platform:billing:write'
  | 'platform:users:read'
  | 'platform:users:write'
  | 'platform:audit:read';

export type Permission = MerchantPermission | PlatformPermission;

export function isPlatformPermission(permission: Permission): permission is PlatformPermission {
  return permission.startsWith('platform:');
}
