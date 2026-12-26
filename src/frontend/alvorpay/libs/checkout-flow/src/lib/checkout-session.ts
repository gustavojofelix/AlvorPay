import { PaymentMethod, PaymentStatus } from '@alvorpay/payments';
import { Money } from '@alvorpay/shared/models';

/** The latest attempt to pay a session. */
export interface CheckoutPayment {
  readonly id: string;
  readonly method: PaymentMethod;
  readonly status: PaymentStatus;
  readonly failureReason: string | null;
  readonly updatedAt: string;
}

/**
 * What a customer may know about one order. Anyone with the address can read it, so it never holds
 * the customer's phone number, or anything else about the merchant.
 */
export interface CheckoutSession {
  readonly id: string;
  readonly merchantName: string;
  readonly merchantReference: string;
  readonly description: string | null;
  readonly amount: Money;
  /** The methods that the merchant may use for this order, decided by the server. */
  readonly methods: readonly PaymentMethod[];
  /**
   * Whether the server would start a payment now. It is false once the order is paid or has expired,
   * and while a payment has no final result.
   */
  readonly acceptsPayment: boolean;
  /** Where the merchant wants the customer to go afterwards. */
  readonly returnUrl: string | null;
  /** Where the customer goes instead when they do not want to pay. */
  readonly cancelUrl: string | null;
  /** Afterwards no payment can start. One that has started still finishes. */
  readonly expiresAt: string;
  readonly payment: CheckoutPayment | null;
}
