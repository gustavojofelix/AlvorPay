import { Observable } from 'rxjs';

export type KeyEnvironment = 'SANDBOX' | 'LIVE';

/** The secret part is never here. It is shown once, when the key is created. */
export interface ApiKey {
  readonly id: string;
  /** The public part, which helps to recognise a key. */
  readonly keyId: string;
  readonly environment: KeyEnvironment;
  readonly createdAt: string;
  readonly revokedAt: string | null;
}

/** Two, so that a key can be replaced without an interruption. */
export const MAX_ACTIVE_KEYS = 2;

/**
 * The API keys of one application.
 *
 * Only admin commands do this today, so there is no HTTP version. The rules are those of the
 * Merchants module (ADR-010). See docs/frontend/backend-dependencies.md.
 */
export abstract class ApiKeysGateway {
  /** Newest first, with the revoked ones. */
  abstract list(applicationId: string): Observable<readonly ApiKey[]>;
  /** Answers with the whole key, which cannot be read again. */
  abstract create(applicationId: string): Observable<string>;
  /** Takes effect on the next request. It cannot be undone. */
  abstract revoke(applicationId: string, id: string): Observable<void>;
}
