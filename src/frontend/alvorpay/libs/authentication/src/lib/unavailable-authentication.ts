import { Injectable, Provider } from '@angular/core';
import { Observable, of, throwError } from 'rxjs';
import { ApiError } from '@alvorpay/shared/models';
import { AuthenticationGateway } from './authentication-gateway';

@Injectable()
class UnavailableAuthentication implements AuthenticationGateway {
  restore(): Observable<null> {
    return of(null);
  }
  signIn = notIntegrated;
  signOut = notIntegrated;
  register = notIntegrated;
  requestPasswordReset = notIntegrated;
  resetPassword = notIntegrated;
}

function notIntegrated(): Observable<never> {
  return throwError(() => new ApiError('not-integrated'));
}

/** For production until the backend of ADR-016 exists: nobody can sign in. */
export function provideUnavailableAuthentication(): Provider {
  return { provide: AuthenticationGateway, useClass: UnavailableAuthentication };
}
