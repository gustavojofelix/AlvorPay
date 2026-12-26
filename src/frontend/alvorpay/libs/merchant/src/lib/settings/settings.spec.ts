import { ComponentFixture, TestBed } from '@angular/core/testing';
import { NEVER, of } from 'rxjs';
import { AuthenticationGateway, SessionStore } from '@alvorpay/authentication';
import { merchantAccount } from '@alvorpay/authentication/testing';
import { I18n, Theme } from '@alvorpay/shared/services';
import { Business } from '../business/business';
import { BusinessGateway } from '../business/business-gateway';
import { SettingsPage } from './settings';

const SUSPENSION = 'não pode iniciar novos pagamentos';

const PROFILE: Business['profile'] = {
  legalName: 'Loja A, Lda',
  taxNumber: '400000000',
  address: null,
  website: null,
  contactName: null,
  contactEmail: null,
  contactPhone: null,
};

const business = (changes: Partial<Business>): Business => ({
  id: 'a',
  name: 'Loja A',
  status: 'ACTIVE',
  verification: 'NOT_SUBMITTED',
  verificationNote: null,
  paymentMethods: ['MPESA'],
  profile: PROFILE,
  isComplete: false,
  ...changes,
});

describe('SettingsPage', () => {
  let fixture: ComponentFixture<SettingsPage>;
  let page: HTMLElement;
  const gateway = {
    get: vi.fn((id: string) =>
      of(
        business(
          id === 'a'
            ? {}
            : {
                id,
                name: 'Loja B',
                status: 'SUSPENDED',
                profile: { ...PROFILE, legalName: 'B, Lda' },
              },
        ),
      ),
    ),
    update: vi.fn(() => of(undefined)),
    requestVerification: vi.fn(() => of(undefined)),
  };
  const account = {
    changePassword: vi.fn(() => of(undefined)),
    rename: vi.fn(() => of(undefined)),
  };

  beforeEach(async () => {
    localStorage.clear();
    HTMLDialogElement.prototype.showModal ??= function (this: HTMLDialogElement) {
      this.open = true;
    };
    HTMLDialogElement.prototype.close ??= function (this: HTMLDialogElement) {
      this.open = false;
    };
    vi.clearAllMocks();
    TestBed.configureTestingModule({
      providers: [
        { provide: BusinessGateway, useValue: gateway },
        {
          provide: AuthenticationGateway,
          useValue: {
            ...account,
            restore: () => NEVER,
            signIn: () =>
              of({
                user: { id: 'u', name: 'Ana', email: 'ana@exemplo.co.mz', isEmailVerified: true },
                staff: null,
                merchants: [
                  merchantAccount({ id: 'a', name: 'Loja A' }),
                  merchantAccount({ id: 'b', name: 'Loja B', status: 'SUSPENDED' }),
                ],
              }),
          },
        },
      ],
    });
    await TestBed.inject(SessionStore).signIn({ email: '', password: '' });
    fixture = TestBed.createComponent(SettingsPage);
    fixture.componentRef.setInput('business', true);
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

  const button = (name: string) =>
    Array.from(page.querySelectorAll('button')).find((candidate) =>
      candidate.textContent?.includes(name),
    ) as HTMLButtonElement;
  async function type(label: string, value: string): Promise<void> {
    const found = Array.from(page.querySelectorAll('dialog[open] label')).find((candidate) =>
      candidate.textContent?.includes(label),
    ) as HTMLLabelElement;
    const control = page.querySelector(`[id="${found.htmlFor}"]`) as HTMLInputElement;
    control.value = value;
    control.dispatchEvent(new Event('input'));
    await fixture.whenStable();
  }

  it('asks for complete details before a verification', async () => {
    expect(button('Pedir verificação').disabled).toBe(true);
    button('Alterar dados da empresa').click();
    await fixture.whenStable();
    await type('NUIT', '123');
    button('Guardar dados').click();
    await fixture.whenStable();
    expect(text()).toContain('O NUIT tem nove algarismos');
    expect(gateway.update).not.toHaveBeenCalled();

    await type('NUIT', '400000001');
    button('Guardar dados').click();
    await fixture.whenStable();
    expect(gateway.update).toHaveBeenCalledWith(
      'a',
      expect.objectContaining({ name: 'Loja A', taxNumber: '400000001', address: null }),
    );
  });

  it('changes the password only with the current one and a long new one', async () => {
    button('Mudar palavra-passe').click();
    await fixture.whenStable();
    await type('Palavra-passe atual', 'antiga');
    await type('Nova palavra-passe', 'curta');
    const submit = page.querySelector('button[form=password]') as HTMLButtonElement;
    submit.click();
    await fixture.whenStable();
    expect(account.changePassword).not.toHaveBeenCalled();
    await type('Nova palavra-passe', 'uma frase bem longa');
    submit.click();
    await fixture.whenStable();
    expect(account.changePassword).toHaveBeenCalledWith('antiga', 'uma frase bem longa');
  });
});
