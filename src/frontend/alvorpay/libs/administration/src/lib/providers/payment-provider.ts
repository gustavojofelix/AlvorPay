import { PaymentMethod } from '@alvorpay/payments';

/** Imitates a provider. It moves no money, and the backend refuses it in production. */
export const MOCK_PROVIDER = 'MOCK';

export const MAX_AVAILABILITY_NOTE_LENGTH = 500;

/** The backend can add values. Anything unknown is shown as it is, and never as ready. */
export const SIMULATION_ONLY = 'SIMULATION_ONLY';
export const NOT_IMPLEMENTED = 'NOT_IMPLEMENTED';

export const PROVIDER_HEALTH = ['HEALTHY', 'DEGRADED', 'DOWN', 'UNKNOWN'] as const;
export type ProviderHealth = (typeof PROVIDER_HEALTH)[number];

export const CAPABILITIES = [
  'statusQuery',
  'cancellation',
  'fullRefund',
  'partialRefund',
  'callbacks',
  'statements',
] as const;
export type Capability = (typeof CAPABILITIES)[number];

export interface PaymentProvider {
  readonly code: string;
  readonly name: string;
  readonly readiness: string;
  /** What is missing, in the words of the backend. */
  readonly note: string;
  /** Whether this deployment has it. */
  readonly isConfigured: boolean;
  /** False while staff have turned it off for new payments. */
  readonly isEnabled: boolean;
  readonly disabledReason: string | null;
  readonly plannedMethods: readonly PaymentMethod[];
  readonly routedMethods: readonly PaymentMethod[];
  /** Null when there is no adapter, so nothing is verified. */
  readonly capabilities: Readonly<Record<Capability, boolean>> | null;
  readonly health: ProviderHealth;
  readonly lastAnswerAt: string | null;
  readonly lastFaultAt: string | null;
}
