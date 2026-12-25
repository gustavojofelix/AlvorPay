import { AUDIT_ACTION_NAMES, describeAuditAction } from './audit-action-names';

describe('describeAuditAction', () => {
  const describePt = (action: string) => describeAuditAction(action, AUDIT_ACTION_NAMES.pt);

  it('names known actions, with their payment method', () => {
    expect(describePt('merchant.suspended')).toBe('Comerciante suspenso');
    expect(describePt('merchant.payment-method-enabled:MPESA')).toBe('Método ativado: M-Pesa');
  });

  it('shows an unknown action as it was recorded', () => {
    expect(describePt('refund.approved:X')).toBe('refund.approved:X');
    expect(describePt('toString')).toBe('toString');
  });
});
