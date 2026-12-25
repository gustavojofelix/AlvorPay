import { Observable } from 'rxjs';
import { Session } from './session';

export interface Credentials {
  readonly email: string;
  readonly password: string;
}

export interface Registration extends Credentials {
  readonly name: string;
  readonly businessName: string;
}

/**
 * What the portal needs from sign-in, and the only place that a real implementation plugs into.
 * The backend does not exist yet. See ADR-015 and ADR-016.
 */
export abstract class AuthenticationGateway {
  /** The current session, or null when nobody is signed in. */
  abstract restore(): Observable<Session | null>;
  abstract signIn(credentials: Credentials): Observable<Session>;
  abstract signOut(): Observable<void>;
  abstract register(registration: Registration): Observable<void>;
  /** Succeeds for unknown addresses too, so that nobody can test who has an account. */
  abstract requestPasswordReset(email: string): Observable<void>;
  abstract resetPassword(token: string, password: string): Observable<void>;
}
