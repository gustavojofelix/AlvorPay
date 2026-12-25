import { PaymentDto, PaymentStatus } from '@alvorpay/payments';
import { PaymentDraft } from '../sandbox-gateway';
import { SCENARIOS } from '../sandbox/scenarios';

const SECOND = 1000;

export interface DemoPayment {
  readonly id: string;
  readonly draft: PaymentDraft;
  readonly createdAt: number;
}

interface Step {
  /** How long after the creation, much shorter than in reality. */
  readonly after: number;
  readonly status: PaymentStatus;
  readonly failureReason?: string;
}

const PENDING: Step = { after: 0, status: 'PENDING' };
const STEPS: Readonly<Record<string, readonly Step[]>> = {
  [SCENARIOS.insufficientFunds]: [
    { after: 3 * SECOND, status: 'FAILED', failureReason: 'INSUFFICIENT_FUNDS' },
  ],
  [SCENARIOS.slowSuccess]: [
    { after: 3 * SECOND, status: 'PROCESSING' },
    { after: 15 * SECOND, status: 'SUCCEEDED' },
  ],
  [SCENARIOS.unclear]: [{ after: 3 * SECOND, status: 'PROCESSING' }],
  [SCENARIOS.noResponse]: [{ after: 20 * SECOND, status: 'EXPIRED' }],
};
const SUCCESS: readonly Step[] = [{ after: 3 * SECOND, status: 'SUCCEEDED' }];

/** The payment as the API would show it at this moment. */
export function viewOf({ id, draft, createdAt }: DemoPayment, now: number): PaymentDto {
  const steps = STEPS[draft.customerPhoneNumber.slice(-3)] ?? SUCCESS;
  const step = steps.findLast(({ after }) => createdAt + after <= now) ?? PENDING;
  return {
    id,
    merchantReference: draft.merchantReference,
    amount: draft.amount,
    currency: draft.currency,
    method: draft.method,
    status: step.status,
    failureReason: step.failureReason ?? null,
    providerReference: step.status === 'SUCCEEDED' ? `DEMO-${id}` : null,
    customerPhoneNumber: mask(draft.customerPhoneNumber),
    createdAt: new Date(createdAt).toISOString(),
    updatedAt: new Date(createdAt + step.after).toISOString(),
  };
}

export function mask(phoneNumber: string): string {
  return phoneNumber.slice(-3).padStart(phoneNumber.length, '*');
}

/** The checks and messages of `CreatePaymentValidator` in the Payments module. */
export function validate(
  draft: PaymentDraft,
  idempotencyKey: string,
): Readonly<Record<string, readonly string[]>> | null {
  const errors = Object.entries({
    idempotencyKey: /^[\x21-\x7E]{1,100}$/.test(idempotencyKey)
      ? null
      : 'The Idempotency-Key header must have 1 to 100 visible characters.',
    merchantReference: /^[A-Za-z0-9._/-]{1,100}$/.test(draft.merchantReference)
      ? null
      : 'Must have 1 to 100 letters, digits, dots, dashes, slashes or underscores.',
    amount: draft.amount > 0 ? null : 'Must be greater than zero.',
    customerPhoneNumber: /^2588[2-7][0-9]{7}$/.test(draft.customerPhoneNumber)
      ? null
      : 'Must be a Mozambican mobile number, such as 258841234567.',
  }).flatMap(([field, message]) => (message ? [[field, [message]] as const] : []));
  return errors.length > 0 ? Object.fromEntries(errors) : null;
}
