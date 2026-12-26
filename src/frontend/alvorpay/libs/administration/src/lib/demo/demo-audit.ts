import { AuditEntry } from '../audit/audit-entry';
import { DemoMerchant } from './demo-merchants';

const ACTOR = 'DEMO-equipa';
const ORIGIN = 'DEMO-computador';

/** What staff must have done for the invented merchants to look as they do. Oldest first. */
export function demoAudit(merchants: readonly DemoMerchant[]): AuditEntry[] {
  return merchants
    .flatMap(({ merchant, suspendedAt, applications }) => {
      const createdAt = Date.parse(merchant.createdAt);
      const own = { merchant, resourceType: 'merchant', resourceId: merchant.id };
      return [
        { ...own, time: createdAt, action: 'merchant.registered' },
        ...merchant.paymentMethods.map((method, index) => ({
          ...own,
          time: createdAt + (index + 1) * 600_000,
          action: `merchant.payment-method-enabled:${method}`,
        })),
        ...applications.map((application) => ({
          merchant,
          time: Date.parse(application.createdAt),
          action: 'application.registered',
          resourceType: 'application',
          resourceId: application.id,
        })),
        ...(suspendedAt ? [{ ...own, time: suspendedAt, action: 'merchant.suspended' }] : []),
      ];
    })
    .sort((a, b) => a.time - b.time)
    .map(({ merchant, time, ...entry }, index) => ({
      ...entry,
      id: demoAuditId(index),
      occurredAt: new Date(time).toISOString(),
      merchant: { id: merchant.id, name: merchant.name },
      actor: ACTOR,
      origin: ORIGIN,
      ipAddress: null,
      correlationId: null,
      details: null,
    }));
}

/** Later entries have higher IDs, which the lists rely on. */
export function demoAuditId(index: number): string {
  return `audit-${String(index).padStart(6, '0')}`;
}
