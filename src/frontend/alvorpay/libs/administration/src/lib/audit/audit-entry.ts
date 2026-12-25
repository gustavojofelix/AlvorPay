/** One action of Alvor staff. The database refuses to change or delete it. */
export interface AuditEntry {
  readonly id: string;
  readonly occurredAt: string;
  /** Null for an action that concerns no merchant. */
  readonly merchant: { readonly id: string; readonly name: string } | null;
  readonly actor: string;
  /** The computer or service that the action came from. */
  readonly origin: string;
  /** Such as `merchant.suspended`. The backend can add actions. */
  readonly action: string;
  readonly resourceType: string;
  readonly resourceId: string;
}
