import { Injectable, InjectionToken, inject } from '@angular/core';
import { Observable, defer, of, switchMap, throwError, timer } from 'rxjs';
import { ApiError } from '@alvorpay/shared/models';
import { AuthenticationGateway, Credentials } from '../authentication-gateway';
import { Session } from '../session';

export const DEMO_AUTHENTICATION_DELAY = new InjectionToken<number>('DEMO_AUTHENTICATION_DELAY');
export const DEMO_SESSION = new InjectionToken<Session>('DEMO_SESSION');

/** Signing in with this address fails, to show the error. */
export const REFUSED_EMAIL = 'recusado@exemplo.co.mz';
const SIGNED_IN_KEY = 'alvorpay.demo-signed-in';

export const DEMO_MERCHANT_SESSION: Session = {
  user: { id: 'demo-user', name: 'Utilizador Exemplo', email: 'utilizador@exemplo.co.mz' },
  merchants: [
    { id: 'demo-merchant-1', name: 'Loja Exemplo', status: 'ACTIVE' },
    { id: 'demo-merchant-2', name: 'Transportes Exemplo', status: 'ACTIVE' },
  ],
};

/** Alvor staff belong to no merchant. */
export const DEMO_STAFF_SESSION: Session = { ...DEMO_MERCHANT_SESSION, merchants: [] };

/** Keeps no email or password. It only notes that someone signed in, until the tab closes. */
@Injectable()
export class DemoAuthenticationGateway implements AuthenticationGateway {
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

  register(): Observable<void> {
    return this.answer(() => of(undefined));
  }

  requestPasswordReset(): Observable<void> {
    return this.answer(() => of(undefined));
  }

  resetPassword(): Observable<void> {
    return this.answer(() => of(undefined));
  }

  private answer<T>(create: () => Observable<T>): Observable<T> {
    return this.delay > 0 ? timer(this.delay).pipe(switchMap(create)) : defer(create);
  }
}
