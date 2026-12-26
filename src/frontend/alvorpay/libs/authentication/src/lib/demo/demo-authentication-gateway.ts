import { Injectable, InjectionToken, inject } from '@angular/core';
import { Observable, defer, of, switchMap, throwError, timer } from 'rxjs';
import { ApiError } from '@alvorpay/shared/models';
import {
  AuthenticationGateway,
  AuthenticatorKey,
  ConfirmedSignIn,
  Credentials,
} from '../authentication-gateway';
import { merchantAccount, staffAccess } from '../../testing';
import { Session } from '../session';

export const DEMO_AUTHENTICATION_DELAY = new InjectionToken<number>('DEMO_AUTHENTICATION_DELAY');
export const DEMO_SESSION = new InjectionToken<Session>('DEMO_SESSION');

/** Signing in with this address fails, to show the error. */
export const REFUSED_EMAIL = 'recusado@exemplo.co.mz';
const SIGNED_IN_KEY = 'alvorpay.demo-signed-in';

export const DEMO_MERCHANT_SESSION: Session = {
  user: {
    id: 'demo-user',
    name: 'Utilizador Exemplo',
    email: 'utilizador@exemplo.co.mz',
    isEmailVerified: true,
  },
  staff: null,
  merchants: [
    merchantAccount({ id: 'demo-merchant-1', name: 'Loja Exemplo' }),
    merchantAccount({ id: 'demo-merchant-2', name: 'Transportes Exemplo' }),
  ],
};

/** Alvor staff belong to no merchant. */
export const DEMO_STAFF_SESSION: Session = {
  ...DEMO_MERCHANT_SESSION,
  staff: staffAccess(),
  merchants: [],
};

/** Keeps no email or password. It only notes that someone signed in, until the tab closes. */
@Injectable()
export class DemoAuthenticationGateway implements AuthenticationGateway {
  readonly acceptsRegistrations = true;
  private readonly delay = inject(DEMO_AUTHENTICATION_DELAY);
  private readonly session = inject(DEMO_SESSION);

  restore(): Observable<Session | null> {
    return of(sessionStorage.getItem(SIGNED_IN_KEY) ? this.session : null);
  }

  signIn({ email }: Credentials): Observable<Session> {
    return this.answer(() => {
      if (email === REFUSED_EMAIL) {
        return throwError(() => new ApiError('unauthorized'));
      }
      sessionStorage.setItem(SIGNED_IN_KEY, 'true');
      return of(this.session);
    });
  }

  signOut(): Observable<void> {
    return this.answer(() => {
      sessionStorage.removeItem(SIGNED_IN_KEY);
      return of(undefined);
    });
  }

  beginSecondFactorSetup(): Observable<AuthenticatorKey> {
    return this.answer(() =>
      of({ key: 'DEMO', uri: 'otpauth://totp/AlvorPay?secret=DEMO&issuer=AlvorPay' }),
    );
  }

  confirmSecondFactor(): Observable<ConfirmedSignIn> {
    return this.answer(() => of({ session: this.session, recoveryCodes: [] }));
  }

  readonly register = this.accept;
  readonly requestPasswordReset = this.accept;
  readonly resetPassword = this.accept;
  readonly acceptInvitation = this.accept;
  readonly requestEmailVerification = this.accept;
  readonly verifyEmail = this.accept;
  readonly changePassword = this.accept;
  readonly rename = this.accept;

  private accept(): Observable<void> {
    return this.answer(() => of(undefined));
  }

  private answer<T>(create: () => Observable<T>): Observable<T> {
    return this.delay > 0 ? timer(this.delay).pipe(switchMap(create)) : defer(create);
  }
}
