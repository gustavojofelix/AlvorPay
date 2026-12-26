/** One action of a person or a service. The database refuses to change or delete it. */
export interface AuditEntry {
  readonly id: string;
  readonly occurredAt: string;
  /** Null for an action that concerns no merchant. The name can be missing. */
  readonly merchant: { readonly id: string; readonly name: string | null } | null;
  /** Such as `user:` and an ID. */
  readonly actor: string;
  /** Where the action came from, such as `portal`. */
  readonly origin: string;
  /** Such as `merchant.suspended`. The backend can add actions. */
  readonly action: string;
  readonly resourceType: string;
  readonly resourceId: string;
  readonly ipAddress: string | null;
  /** Finds the matching lines in the technical logs. */
  readonly correlationId: string | null;
  readonly details: Readonly<Record<string, string>> | null;
}
