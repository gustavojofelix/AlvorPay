import { ComponentFixture, TestBed } from '@angular/core/testing';
import { of } from 'rxjs';
import { AuthenticationGateway, SessionStore } from '@alvorpay/authentication';
import { I18n, Theme } from '@alvorpay/shared/services';
import { SettingsPage } from './settings';

const SUSPENSION = 'não pode iniciar novos pagamentos';

describe('SettingsPage', () => {
  let fixture: ComponentFixture<SettingsPage>;
  let page: HTMLElement;

  beforeEach(async () => {
    localStorage.clear();
    TestBed.configureTestingModule({
      providers: [
        {
          provide: AuthenticationGateway,
          useValue: {
            signIn: () =>
              of({
                user: { id: 'u', name: 'Ana', email: 'ana@exemplo.co.mz' },
                merchants: [
                  { id: 'a', name: 'Loja A', status: 'ACTIVE' },
                  { id: 'b', name: 'Loja B', status: 'SUSPENDED' },
                ],
              }),
          },
        },
      ],
    });
    await TestBed.inject(SessionStore).signIn({ email: '', password: '' });
    fixture = TestBed.createComponent(SettingsPage);
    page = fixture.nativeElement;
    await fixture.whenStable();
  });

  const text = () => page.textContent?.replace(/\s+/g, ' ') ?? '';
  const radio = (value: string) =>
    page.querySelector(`input[value="${value}"]`) as HTMLInputElement;

  it('changes the language at once', async () => {
    expect(radio('pt').checked).toBe(true);
    radio('en').click();
    await fixture.whenStable();
    expect(page.querySelector('h1')?.textContent).toContain('Settings');
    expect(TestBed.inject(I18n).language()).toBe('en');
  });

  it('changes the theme, and follows a change made elsewhere', async () => {
    expect(radio('system').checked).toBe(true);
    radio('dark').click();
    expect(TestBed.inject(Theme).preference()).toBe('dark');
    TestBed.inject(Theme).choose('light');
    await fixture.whenStable();
    expect(radio('light').checked).toBe(true);
  });

  it('shows the user and the chosen merchant, and explains a suspension', async () => {
    expect(text()).toContain('ana@exemplo.co.mz');
    expect(text()).toContain('Loja A');
    expect(text()).toContain('Ativa');
    expect(text()).not.toContain(SUSPENSION);

    TestBed.inject(SessionStore).chooseMerchant('b');
    await fixture.whenStable();
    expect(text()).toContain('Loja B');
    expect(text()).not.toContain('Loja A');
    expect(text()).toContain(SUSPENSION);
  });
});
