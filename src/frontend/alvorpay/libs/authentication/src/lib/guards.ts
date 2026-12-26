import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { Permission } from './permissions';
import { SessionStore } from './session-store';

/**
 * Sends visitors to the sign-in page and back afterwards.
 * It only improves the experience: the server decides who can read what.
 */
export const signedInGuard: CanActivateFn = async (_, state) => {
  const session = inject(SessionStore);
  const router = inject(Router);
  await session.restore();
  return (
    session.signedIn() ||
    router.createUrlTree(['/login'], {
      queryParams: state.url === '/' ? {} : { returnUrl: state.url },
    })
  );
};

/** For pages that everyone can read. It does not wait, so they open without the server. */
export const openToEveryoneGuard: CanActivateFn = () => {
  void inject(SessionStore).restore();
  return true;
};

/** Keeps signed-in users away from the sign-in pages. */
export const signedOutGuard: CanActivateFn = async () => {
  const session = inject(SessionStore);
  const router = inject(Router);
  await session.restore();
  return !session.signedIn() || router.createUrlTree(['/']);
};

/** The second step only makes sense just after the password. */
export const secondFactorGuard: CanActivateFn = () =>
  inject(SessionStore).signInStep() !== null || inject(Router).createUrlTree(['/login']);

/**
 * Explains a missing permission before a page asks for data that the server would refuse.
 * Use it below `signedInGuard`, on a page that a link can lead to.
 */
export function permissionGuard(permission: Permission): CanActivateFn {
  return () => inject(SessionStore).can(permission) || inject(Router).createUrlTree(['/no-access']);
}
