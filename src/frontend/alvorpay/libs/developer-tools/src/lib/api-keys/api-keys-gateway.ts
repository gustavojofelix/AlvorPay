import { Observable } from 'rxjs';

export const KEY_ENVIRONMENTS = ['SANDBOX', 'LIVE'] as const;
export type KeyEnvironment = (typeof KEY_ENVIRONMENTS)[number];

/** What a key may be used for. People, keys and webhooks are never among them. */
export const KEY_SCOPES = [
  'payments:read',
  'payments:write',
  'refunds:read',
  'refunds:write',
  'checkout:write',
] as const;
export type KeyScope = (typeof KEY_SCOPES)[number];

/** The secret part is never here. It is shown once, when the key is created. */
export interface ApiKey {
  readonly id: string;
  /** The public part, which helps to recognise a key. */
  readonly keyId: string;
  readonly environment: KeyEnvironment;
  readonly scopes: readonly string[];
  readonly createdAt: string;
  /** Updated now and then, not with every request. */
  readonly lastUsedAt: string | null;
  readonly revokedAt: string | null;
}

/** Two, so that a key can be replaced without an interruption. */
export const MAX_ACTIVE_KEYS = 2;

/** The API keys of one application. The rules are those of the Merchants module (ADR-010). */
export abstract class ApiKeysGateway {
  /** Newest first, with the revoked ones. */
  abstract list(applicationId: string): Observable<readonly ApiKey[]>;
  /** Answers with the whole key, which cannot be read again. */
  abstract create(applicationId: string, scopes: readonly KeyScope[]): Observable<string>;
  /** Answers with a new key that may do the same. The old one works until it is revoked. */
  abstract rotate(applicationId: string, id: string): Observable<string>;
  /** Takes effect on the next request. It cannot be undone. */
  abstract revoke(applicationId: string, id: string): Observable<void>;
}
