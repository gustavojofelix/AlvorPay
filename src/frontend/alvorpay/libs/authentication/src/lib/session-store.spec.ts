import { TestBed } from '@angular/core/testing';
import { of, throwError } from 'rxjs';
import { ApiError } from '@alvorpay/shared/models';
import { merchantAccount } from '../testing';
import { AuthenticationGateway } from './authentication-gateway';
import { Session } from './session';
import { SessionStore } from './session-store';

const SESSION: Session = {
  user: { id: 'u', name: 'Ana', email: 'ana@exemplo.co.mz', isEmailVerified: true },
  staff: null,
  merchants: [merchantAccount({ id: 'a', name: 'A' }), merchantAccount({ id: 'b', name: 'B' })],
};

describe('SessionStore', () => {
  const gateway = { restore: vi.fn(), signIn: vi.fn(), signOut: vi.fn() };
  let store: SessionStore;

  beforeEach(() => {
    vi.resetAllMocks();
    TestBed.configureTestingModule({
      providers: [{ provide: AuthenticationGateway, useValue: gateway }],
    });
    store = TestBed.inject(SessionStore);
  });

  it('asks for an existing session only once', async () => {
    gateway.restore.mockReturnValue(of(SESSION));
    await Promise.all([store.restore(), store.restore()]);
    expect(gateway.restore).toHaveBeenCalledTimes(1);
    expect(store.user()?.name).toBe('Ana');
  });

  it('treats a failed check as signed out', async () => {
    gateway.restore.mockReturnValue(throwError(() => new ApiError('offline')));
    await store.restore();
    expect(store.signedIn()).toBe(false);
  });

  it('starts with the first merchant and refuses one the user does not belong to', async () => {
    gateway.signIn.mockReturnValue(of(SESSION));
    await store.signIn({ email: '', password: '' });
    expect(store.merchant()?.id).toBe('a');
    store.chooseMerchant('b');
    expect(store.merchant()?.id).toBe('b');
    store.chooseMerchant('stranger');
    expect(store.merchant()?.id).toBe('a');
  });

  it('stays signed in when signing out fails', async () => {
    gateway.signIn.mockReturnValue(of(SESSION));
    gateway.signOut.mockReturnValue(throwError(() => new ApiError('offline')));
    await store.signIn({ email: '', password: '' });
    await expect(store.signOut()).rejects.toBeInstanceOf(ApiError);
    expect(store.signedIn()).toBe(true);
  });

  it('forgets everything after signing out, and stores nothing in the browser', async () => {
    gateway.signIn.mockReturnValue(of(SESSION));
    gateway.signOut.mockReturnValue(of(undefined));
    localStorage.clear();
    await store.signIn({ email: 'ana@exemplo.co.mz', password: 'secret' });
    expect(localStorage).toHaveLength(0);
    await store.signOut();
    expect(store.user()).toBeNull();
    expect(store.merchant()).toBeNull();
  });
});
