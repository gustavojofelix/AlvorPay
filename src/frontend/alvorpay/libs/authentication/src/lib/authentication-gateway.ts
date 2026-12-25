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
 * What the portal needs from sign-in. How users sign in is undecided (OD-T9), so this is the
 * only place that a real implementation has to plug into. See ADR-015.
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
