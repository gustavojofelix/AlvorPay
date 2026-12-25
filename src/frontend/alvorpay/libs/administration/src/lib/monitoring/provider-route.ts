import { PaymentMethod } from '@alvorpay/payments';

/** Imitates a provider. It moves no money, and the backend refuses it in production. */
export const MOCK_PROVIDER = 'MOCK';

/** Where the payments of one method go, and what became of the recent ones. */
export interface ProviderRoute {
  readonly method: PaymentMethod;
  /** Null when no provider handles the method, so payments with it are refused. */
  readonly provider: string | null;
  /** Whether AlvorPay can ask the provider for the result of a payment. */
  readonly statusQuery: boolean;
  /** Payments created in the last days. */
  readonly succeeded: number;
  readonly failed: number;
  /** No final result yet. */
  readonly open: number;
}
