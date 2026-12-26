import { Component } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { of, throwError } from 'rxjs';
import { AuthenticationGateway, Session, SessionStore } from '@alvorpay/authentication';
import { merchantAccount } from '@alvorpay/authentication/testing';
import { Toaster } from '@alvorpay/design-system/components';
import { ApiError } from '@alvorpay/shared/models';
import { APP_CONFIG } from '@alvorpay/shared/services';
import { PortalShell } from './portal-shell';

@Component({ template: '' })
class Page {}

const SESSION: Session = {
  user: { id: 'u', name: 'Ana Macuácua', email: 'ana@exemplo.co.mz', isEmailVerified: true },
  staff: null,
  merchants: [
    merchantAccount({ id: 'a', name: 'Loja A' }),
    merchantAccount({ id: 'b', name: 'Loja B' }),
  ],
};

describe('PortalShell', () => {
  const gateway = { signIn: () => of(SESSION), signOut: vi.fn() };
  let fixture: ComponentFixture<PortalShell>;
  let shell: HTMLElement;

  beforeEach(async () => {
    localStorage.clear();
    TestBed.configureTestingModule({
      providers: [
        provideRouter([
          { path: 'dashboard', component: Page },
          { path: 'login', component: Page },
        ]),
        { provide: AuthenticationGateway, useValue: gateway },
        {
          provide: APP_CONFIG,
          useValue: { environment: 'testing', apiBaseUrl: '/api/v1', demonstration: true },
        },
      ],
    });
    await TestBed.inject(SessionStore).signIn({ email: '', password: '' });
    fixture = TestBed.createComponent(PortalShell);
    fixture.componentRef.setInput('sections', [
      { items: [{ label: 'Painel', icon: 'dashboard', link: '/dashboard' }] },
    ]);
    shell = fixture.nativeElement;
    await TestBed.inject(Router).navigateByUrl('/dashboard');
    await fixture.whenStable();
  });

  const button = (text: string) =>
    Array.from(shell.querySelectorAll('button')).find((candidate) =>
      `${candidate.getAttribute('aria-label')} ${candidate.textContent}`.includes(text),
    ) as HTMLButtonElement;

  it('marks the current page in the menu', () => {
    expect(shell.querySelector('nav a[aria-current=page]')?.textContent).toContain('Painel');
  });

  it('always says when data is invented', () => {
    expect(shell.textContent).toContain('os dados são fictícios');
  });

  it('changes merchant', async () => {
    button('Loja B').click();
    await fixture.whenStable();
    expect(TestBed.inject(SessionStore).merchant()?.id).toBe('b');
  });

  it('names the area only for people without a merchant', async () => {
    fixture.componentRef.setInput('area', 'Administração');
    await fixture.whenStable();
    expect(shell.textContent).not.toContain('Administração');
    TestBed.inject(SessionStore).clear();
    await fixture.whenStable();
    expect(shell.textContent).toContain('Administração');
  });

  it('returns to the sign-in page after signing out', async () => {
    gateway.signOut.mockReturnValue(of(undefined));
    button('Terminar sessão').click();
    await vi.waitFor(() => expect(TestBed.inject(Router).url).toBe('/login'));
  });

  it('offers visitors a link to sign in, and nothing of an account', async () => {
    TestBed.inject(SessionStore).clear();
    await fixture.whenStable();
    expect(shell.querySelector('a[href="/login"]')?.textContent).toContain('Iniciar sessão');
    expect(button('Conta de')).toBeUndefined();
    expect(button('Notificações')).toBeUndefined();
  });

  it('says so when signing out fails', async () => {
    gateway.signOut.mockReturnValue(throwError(() => new ApiError('offline')));
    button('Terminar sessão').click();
    await vi.waitFor(() =>
      expect(TestBed.inject(Toaster).toasts()[0]?.message).toContain('Continua com a sessão'),
    );
    expect(TestBed.inject(Router).url).toBe('/dashboard');
  });
});
