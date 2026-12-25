import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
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
