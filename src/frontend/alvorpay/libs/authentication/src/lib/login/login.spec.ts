import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { APP_CONFIG } from '@alvorpay/shared/services';
import { REFUSED_EMAIL } from '../demo/demo-authentication-gateway';
import { provideDemoAuthentication } from '../demo/provide-demo-authentication';
import { SessionStore } from '../session-store';
import { LoginPage } from './login';

describe('LoginPage', () => {
  let fixture: ComponentFixture<LoginPage>;
  let page: HTMLElement;

  beforeEach(async () => {
    localStorage.clear();
    sessionStorage.clear();
    TestBed.configureTestingModule({
      providers: [
        provideRouter([]),
        provideDemoAuthentication({ delay: 0 }),
        {
          provide: APP_CONFIG,
          useValue: { environment: 'testing', apiBaseUrl: '/api/v1', demonstration: true },
        },
      ],
    });
    fixture = TestBed.createComponent(LoginPage);
    page = fixture.nativeElement;
    await fixture.whenStable();
  });

  async function submit(email: string, password: string): Promise<void> {
    const inputs = page.querySelectorAll('input');
    [email, password].forEach((value, index) => {
      inputs[index].value = value;
      inputs[index].dispatchEvent(new Event('input'));
    });
    page.querySelector('form')?.dispatchEvent(new Event('submit'));
    await fixture.whenStable();
  }

  it('explains what is missing, and connects each message to its field', async () => {
    await submit('ana', '');
    const [email, password] = Array.from(page.querySelectorAll('input'));
    expect(page.textContent).toContain('Escreva um email válido');
    expect(email.getAttribute('aria-invalid')).toBe('true');
    const message = page.querySelector(`#${password.getAttribute('aria-describedby')}`);
    expect(message?.textContent).toContain('Preencha este campo');
  });

  it('offers an account to visitors, but not to staff', async () => {
    expect(page.querySelector('a[href="/register"]')).not.toBeNull();
    fixture.componentRef.setInput('staff', true);
    await fixture.whenStable();
    expect(page.querySelector('a[href="/register"]')).toBeNull();
    expect(page.textContent).toContain('Acesso reservado à equipa da Alvor');
  });

  it('does not say which of the two was wrong', async () => {
    await submit(REFUSED_EMAIL, 'secret');
    expect(page.querySelector('[role=alert]')?.textContent).toContain(
      'Email ou palavra-passe incorretos',
    );
  });

  it('continues to the requested page', async () => {
    const navigate = vi.spyOn(TestBed.inject(Router), 'navigateByUrl').mockResolvedValue(true);
    fixture.componentRef.setInput('returnUrl', '/transactions');
    await submit('ana@exemplo.co.mz', 'secret');
    expect(TestBed.inject(SessionStore).signedIn()).toBe(true);
    expect(navigate).toHaveBeenCalledWith('/transactions');
  });
});
