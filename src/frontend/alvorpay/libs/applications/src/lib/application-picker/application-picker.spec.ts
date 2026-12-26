import { TestBed } from '@angular/core/testing';
import { NEVER, Observable, of, throwError } from 'rxjs';
import { AuthenticationGateway, SessionStore } from '@alvorpay/authentication';
import { merchantAccount } from '@alvorpay/authentication/testing';
import { ApiError } from '@alvorpay/shared/models';
import { application } from '../../testing';
import { Application } from '../application';
import { ApplicationStore } from '../application-store';
import { ApplicationsGateway } from '../applications-gateway';
import { ApplicationPicker } from './application-picker';

const SESSION = {
  user: { id: 'u', name: 'Ana', email: 'a@b.mz', isEmailVerified: true },
  staff: null,
  merchants: [merchantAccount({ id: 'a', name: 'A' }), merchantAccount({ id: 'b', name: 'B' })],
};

describe('ApplicationPicker', () => {
  async function render(list: (merchantId: string) => Observable<readonly Application[]>) {
    localStorage.clear();
    TestBed.configureTestingModule({
      providers: [
        { provide: ApplicationsGateway, useValue: { list } },
        { provide: AuthenticationGateway, useValue: { signIn: () => of(SESSION) } },
      ],
    });
    await TestBed.inject(SessionStore).signIn({ email: '', password: '' });
    const fixture = TestBed.createComponent(ApplicationPicker);
    // A list that never arrives would keep `whenStable` waiting.
    await new Promise((resolve) => setTimeout(resolve));
    fixture.detectChanges();
    return { fixture, root: fixture.nativeElement as HTMLElement };
  }

  const two = (merchantId: string) =>
    of(
      [1, 2].map((n) => application({ id: `${merchantId}${n}`, merchantId, name: `Sistema ${n}` })),
    );

  it('starts with the first application, and never keeps one of another merchant', async () => {
    const { fixture, root } = await render(two);
    const store = TestBed.inject(ApplicationStore);
    expect(store.selectedId()).toBe('a1');
    const select = root.querySelector('select') as HTMLSelectElement;
    select.value = 'a2';
    select.dispatchEvent(new Event('change'));
    expect(store.selectedId()).toBe('a2');

    TestBed.inject(SessionStore).chooseMerchant('b');
    expect(store.selected()?.merchantId).not.toBe('a');
    await fixture.whenStable();
    expect(store.selectedId()).toBe('b1');
  });

  it('explains a missing backend, a merchant without applications, and waiting', async () => {
    const failed = await render(() => throwError(() => new ApiError('not-integrated')));
    expect(failed.root.textContent).toContain('ainda não está ligada');
    TestBed.resetTestingModule();
    const empty = await render(() => of([]));
    expect(empty.root.textContent).toContain('Ainda não há aplicações');
    TestBed.resetTestingModule();
    const waiting = await render(() => NEVER);
    expect(waiting.root.querySelector('ds-skeleton')).not.toBeNull();
  });
});
