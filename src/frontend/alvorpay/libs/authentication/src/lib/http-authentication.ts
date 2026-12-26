import { Injectable, Provider, inject } from '@angular/core';
import { Observable, catchError, forkJoin, map, of, switchMap, throwError } from 'rxjs';
import {
  AuthenticatorKeyResponse,
  OwnMerchantResponse,
  SessionResponse,
  SignInResponse,
} from '@alvorpay/shared/api-contract';
import { ApiError } from '@alvorpay/shared/models';
import { Api, toApiError } from '@alvorpay/shared/services';
import { knownValue } from '@alvorpay/shared/utilities';
import {
  AuthenticationGateway,
  AuthenticatorKey,
  ConfirmedSignIn,
  Credentials,
} from './authentication-gateway';
import { Session, SignInStep } from './session';

const STEPS = ['SET_UP_AUTHENTICATOR', 'ENTER_CODE', 'COMPLETE'] as const;
const MERCHANT_STATUSES = ['ACTIVE', 'SUSPENDED'] as const;

/** The session is a cookie that scripts cannot read, so nothing is kept here. See ADR-016. */
@Injectable()
export class HttpAuthentication implements AuthenticationGateway {
  private readonly api = inject(Api);
  readonly acceptsRegistrations = false;

  restore(): Observable<Session | null> {
    return this.readSession().pipe(
      catchError((error: unknown) =>
        toApiError(error).kind === 'unauthorized' ? of(null) : throwError(() => error),
      ),
    );
  }

  signIn(credentials: Credentials): Observable<Session | SignInStep> {
    return this.api.post<SignInResponse>('/auth/sign-in', credentials).pipe(
      switchMap(({ nextStep }) => {
        const step = knownValue(STEPS, nextStep);
        return step === 'COMPLETE' ? this.readSession() : of(step);
      }),
    );
  }

  signOut(): Observable<void> {
    return this.api.post('/auth/sign-out');
  }

  beginSecondFactorSetup(): Observable<AuthenticatorKey> {
    return this.api.post<AuthenticatorKeyResponse>('/auth/second-factor/setup');
  }

  confirmSecondFactor(code: string): Observable<ConfirmedSignIn> {
    return this.api
      .post<SignInResponse>('/auth/second-factor', { code })
      .pipe(
        switchMap(({ recoveryCodes }) =>
          this.readSession().pipe(map((session) => ({ session, recoveryCodes }))),
        ),
      );
  }

  register(): Observable<never> {
    return throwError(() => new ApiError('not-integrated'));
  }

  requestPasswordReset(email: string): Observable<void> {
    return this.api.post('/auth/password-reset-requests', { email });
  }

  resetPassword(token: string, password: string): Observable<void> {
    return this.api.post('/auth/password-resets', { token, password });
  }

  acceptInvitation(token: string, password: string): Observable<void> {
    return this.api.post('/auth/invitations/accept', { token, password });
  }

  requestEmailVerification(): Observable<void> {
    return this.api.post('/auth/email-verification-requests');
  }

  verifyEmail(token: string): Observable<void> {
    return this.api.post('/auth/email-verifications', { token });
  }

  changePassword(currentPassword: string, newPassword: string): Observable<void> {
    return this.api.put('/auth/password', { currentPassword, newPassword });
  }

  rename(name: string): Observable<void> {
    return this.api.put('/auth/profile', { name });
  }

  private readSession(): Observable<Session> {
    return forkJoin({
      session: this.api.get<SessionResponse>('/auth/session'),
      merchants: this.api.get<readonly OwnMerchantResponse[]>('/portal/merchants'),
    }).pipe(map(({ session, merchants }) => toSession(session, merchants)));
  }
}

function toSession(
  { user, staffRole, permissions, memberships }: SessionResponse,
  merchants: readonly OwnMerchantResponse[],
): Session {
  return {
    user,
    staff: staffRole === null ? null : { role: staffRole, permissions },
    merchants: merchants.map(({ id, name, status, role }) => ({
      id,
      name,
      role,
      status: knownValue(MERCHANT_STATUSES, status),
      permissions: memberships.find(({ merchantId }) => merchantId === id)?.permissions ?? [],
    })),
  };
}

export function provideHttpAuthentication(): Provider {
  return { provide: AuthenticationGateway, useClass: HttpAuthentication };
}
