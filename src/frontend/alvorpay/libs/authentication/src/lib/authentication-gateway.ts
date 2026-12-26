import { Observable } from 'rxjs';
import { Session, SignInStep } from './session';

export interface Credentials {
  readonly email: string;
  readonly password: string;
}

export interface Registration extends Credentials {
  readonly name: string;
  readonly businessName: string;
}

/** For an authenticator app: the key to type, and the address behind the QR code. */
export interface AuthenticatorKey {
  readonly key: string;
  readonly uri: string;
}

export interface ConfirmedSignIn {
  readonly session: Session;
  /** Only after a first setup. They cannot be read again. */
  readonly recoveryCodes: readonly string[];
}

/** What the portal needs from sign-in, and the only place that an implementation plugs into. */
export abstract class AuthenticationGateway {
  /** False while accounts are opened by invitation only (OD-R5). */
  abstract readonly acceptsRegistrations: boolean;
  /** The current session, or null when nobody is signed in. */
  abstract restore(): Observable<Session | null>;
  /** Answers with the missing step while the server wants a second factor. */
  abstract signIn(credentials: Credentials): Observable<Session | SignInStep>;
  abstract signOut(): Observable<void>;
  abstract beginSecondFactorSetup(): Observable<AuthenticatorKey>;
  /** Accepts a code of the app, or a recovery code. */
  abstract confirmSecondFactor(code: string): Observable<ConfirmedSignIn>;
  abstract register(registration: Registration): Observable<void>;
  /** Succeeds for unknown addresses too, so that nobody can test who has an account. */
  abstract requestPasswordReset(email: string): Observable<void>;
  abstract resetPassword(token: string, password: string): Observable<void>;
  abstract acceptInvitation(token: string, password: string): Observable<void>;
  abstract requestEmailVerification(): Observable<void>;
  abstract verifyEmail(token: string): Observable<void>;
  /** Ends every other session of the user. */
  abstract changePassword(currentPassword: string, newPassword: string): Observable<void>;
  abstract rename(name: string): Observable<void>;
}
