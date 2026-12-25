/** A payment as `GET /api/v1/payments` sends it. It mirrors `PaymentView` in the Payments module. */
export interface PaymentDto {
  readonly id: string;
  readonly merchantReference: string;
  /** In minor units. */
  readonly amount: number;
  readonly currency: string;
  readonly method: string;
  readonly status: string;
  readonly failureReason: string | null;
  readonly providerReference: string | null;
  readonly customerPhoneNumber: string;
  readonly createdAt: string;
  readonly updatedAt: string;
}
