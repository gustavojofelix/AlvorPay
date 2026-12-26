import { TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { of, throwError } from 'rxjs';
import {
  Merchant,
  MerchantAdministrationGateway,
  MerchantApplication,
} from '@alvorpay/administration';
import { openPage } from '@alvorpay/applications/testing';
import { AuthenticationGateway, Permission } from '@alvorpay/authentication';
import { sessionOf, staffAccess } from '@alvorpay/authentication/testing';
import { ApiError } from '@alvorpay/shared/models';
import { MERCHANT_MANAGEMENT_ROUTES } from './merchant-management.routes';

const MERCHANT: Merchant = {
  id: 'm1',
  name: 'Loja A',
  status: 'ACTIVE',
  verification: 'SUBMITTED',
  verificationNote: null,
  paymentMethods: ['MPESA'],
  currencies: ['MZN'],
  profile: {
    legalName: 'Loja A, Lda.',
    taxNumber: '400000000',
    address: null,
    website: null,
    contactName: null,
    contactEmail: null,
    contactPhone: null,
    isComplete: false,
  },
  limits: {
    minAmount: null,
    maxAmount: { amount: 5_000_050, currency: 'MZN' },
    dailyAmount: null,
  },
  createdAt: '2026-03-18T09:30:00Z',
  updatedAt: '2026-03-18T09:31:00Z',
};
const APPLICATION: MerchantApplication = {
  id: 'a1',
  merchantId: 'm1',
  merchantName: 'Loja A',
  name: 'Loja online',
  description: null,
  status: 'ACTIVE',
  paymentMethods: [],
  activeKeys: 1,
  createdAt: '2026-03-18T09:30:00Z',
};

describe('merchant management pages', () => {
  const gateway = {
    merchants: vi.fn(),
    merchant: vi.fn(),
    register: vi.fn(),
    changeStatus: vi.fn(),
    changePaymentMethod: vi.fn(),
    changeLimits: vi.fn(),
    decideVerification: vi.fn(),
    inviteOwner: vi.fn(),
    members: vi.fn(),
    changeApplicationStatus: vi.fn(),
    applications: vi.fn(),
    registerApplication: vi.fn(),
  };
  const open = (url: string, permissions?: readonly Permission[]) => {
    const staff = permissions ? staffAccess({ permissions }) : staffAccess();
    return openPage(MERCHANT_MANAGEMENT_ROUTES, url, [
      {
        provide: AuthenticationGateway,
        useValue: { signIn: () => of(sessionOf({ staff, merchants: [] })) },
      },
      { provide: MerchantAdministrationGateway, useValue: gateway },
    ]);
  };
  const submit = async ({ page, settle }: Awaited<ReturnType<typeof open>>) => {
    page
      .querySelector('dialog[open] form')
      ?.dispatchEvent(new Event('submit', { cancelable: true }));
    await settle();
  };
  const url = () => TestBed.inject(Router).url;
  /** The last button with this text, which is the one in the open dialog. */
  const lastButton = (page: HTMLElement, name: string) =>
    Array.from(page.querySelectorAll('button'))
      .filter((button) => button.textContent?.trim() === name)
      .at(-1);

  beforeEach(() => {
    gateway.merchants.mockReset().mockReturnValue(of({ items: [MERCHANT], nextCursor: null }));
    gateway.merchant.mockReset().mockReturnValue(of(MERCHANT));
    gateway.register.mockReset().mockReturnValue(of('m2'));
    gateway.changeStatus.mockReset().mockReturnValue(of(undefined));
    gateway.changePaymentMethod.mockReset().mockReturnValue(of(undefined));
    for (const mock of [
      gateway.changeLimits,
      gateway.decideVerification,
      gateway.inviteOwner,
      gateway.changeApplicationStatus,
    ]) {
      mock.mockReset().mockReturnValue(of(undefined));
    }
    gateway.members.mockReset().mockReturnValue(
      of([
        {
          id: 'u1',
          name: 'Ana',
          email: 'ana@exemplo.co.mz',
          role: 'OWNER',
          status: 'ACTIVE',
          addedAt: '2026-03-18T09:30:00Z',
        },
      ]),
    );
    gateway.applications
      .mockReset()
      .mockReturnValue(of({ items: [APPLICATION], nextCursor: null }));
    gateway.registerApplication.mockReset().mockReturnValue(of('a2'));
  });

  describe('list', () => {
    it('shows each merchant, with a link to its page', async () => {
      const { text, link } = await open('/merchants');
      expect(text()).toContain('M-Pesa');
      expect(link('Loja A')?.getAttribute('href')).toBe('/merchants/m1');
    });

    it('filters by verification, and offers no registration to a reader', async () => {
      const { text, button } = await open('/merchants?verification=SUBMITTED', [
        'platform:merchants:read',
      ]);
      expect(gateway.merchants).toHaveBeenCalledWith({ verification: 'SUBMITTED', limit: 20 });
      expect(text()).toContain('À espera de decisão');
      expect(button('Registar comerciante')).toBeUndefined();
    });

    it('filters by the status of the address', async () => {
      gateway.merchants.mockReturnValue(of({ items: [], nextCursor: null }));
      const { text } = await open('/merchants?status=SUSPENDED');
      expect(gateway.merchants).toHaveBeenCalledWith({ status: 'SUSPENDED', limit: 20 });
      expect(text()).toContain('Nenhum comerciante com estes filtros');
    });

    it('registers a merchant and opens its page', async () => {
      const { page, click, type, settle, text } = await open('/merchants');
      await click('Registar comerciante');
      expect(text()).toContain('O registo não verifica a empresa');
      lastButton(page, 'Registar comerciante')?.click();
      await settle();
      expect(gateway.register).not.toHaveBeenCalled();
      expect(text()).toContain('Escreva um nome');

      await type('Nome', ' Loja B ');
      lastButton(page, 'Registar comerciante')?.click();
      await settle();
      expect(gateway.register).toHaveBeenCalledWith('Loja B');
      expect(url()).toBe('/merchants/m2');
    });
  });

  describe('page of a merchant', () => {
    it('suspends only after confirming', async () => {
      const { page, click, settle, text } = await open('/merchants/m1');
      await click('Suspender');
      expect(text()).toContain('Suspender Loja A?');
      expect(gateway.changeStatus).not.toHaveBeenCalled();
      gateway.merchant.mockReturnValue(of({ ...MERCHANT, status: 'SUSPENDED' }));
      lastButton(page, 'Suspender')?.click();
      await settle();
      expect(gateway.changeStatus).toHaveBeenCalledWith('m1', 'SUSPENDED');
      expect(text()).toContain('não pode iniciar novos pagamentos');
    });

    it('explains why a change failed', async () => {
      gateway.changeStatus.mockReturnValue(throwError(() => new ApiError('forbidden')));
      const { page, click, settle, text } = await open('/merchants/m1');
      await click('Suspender');
      lastButton(page, 'Suspender')?.click();
      await settle();
      expect(text()).toContain('Não tem permissão');
      expect(page.querySelector('dialog[open]')).toBeNull();
    });

    it('enables a method at once, and asks before disabling one', async () => {
      const { page, click, settle, text } = await open('/merchants/m1');
      await click('Ativar e-Mola');
      expect(gateway.changePaymentMethod).toHaveBeenCalledWith('m1', 'EMOLA', true);
      gateway.changePaymentMethod.mockClear();
      await click('Desativar M-Pesa');
      expect(text()).toContain('passam a ser recusados');
      expect(gateway.changePaymentMethod).not.toHaveBeenCalled();
      const confirm = page.querySelector<HTMLButtonElement>('dialog[open] footer button.danger');
      confirm?.click();
      await settle();
      expect(gateway.changePaymentMethod).toHaveBeenCalledWith('m1', 'MPESA', false);
    });

    it('registers an application', async () => {
      const { page, click, type, settle } = await open('/merchants/m1');
      await click('Registar aplicação');
      await type('Nome da aplicação', 'Balcão');
      lastButton(page, 'Registar aplicação')?.click();
      await settle();
      expect(gateway.registerApplication).toHaveBeenCalledWith('m1', 'Balcão');
      expect(page.querySelector('dialog[open]')).toBeNull();
      expect(gateway.applications).toHaveBeenCalledTimes(2);
    });

    it('offers no new application to a suspended merchant', async () => {
      gateway.merchant.mockReturnValue(of({ ...MERCHANT, status: 'SUSPENDED' }));
      const { button, text } = await open('/merchants/m1');
      expect(button('Registar aplicação')).toBeUndefined();
      expect(button('Reativar')).toBeDefined();
      expect(text()).toContain('não pode ter novas aplicações');
    });

    it('accepts a verification only after confirming', async () => {
      const { page, click, settle, text } = await open('/merchants/m1');
      expect(text()).toContain('Loja A, Lda.');
      await click('Aceitar verificação');
      expect(gateway.decideVerification).not.toHaveBeenCalled();
      page.querySelector<HTMLButtonElement>('dialog[open] footer button:last-of-type')?.click();
      await settle();
      expect(gateway.decideVerification).toHaveBeenCalledWith('m1', true, null);
    });

    it('rejects a verification only with a reason', async () => {
      const opened = await open('/merchants/m1');
      await opened.click('Rejeitar verificação');
      await submit(opened);
      expect(gateway.decideVerification).not.toHaveBeenCalled();
      await opened.type('Motivo', 'Falta o NUIT');
      await submit(opened);
      expect(gateway.decideVerification).toHaveBeenCalledWith('m1', false, 'Falta o NUIT');
    });

    it('decides nothing that the merchant did not ask for', async () => {
      gateway.merchant.mockReturnValue(of({ ...MERCHANT, verification: 'NOT_SUBMITTED' }));
      expect((await open('/merchants/m1')).button('Aceitar verificação')).toBeUndefined();
    });

    it('changes the limits as exact amounts, in order', async () => {
      const opened = await open('/merchants/m1');
      expect(opened.text()).toContain('50 000,50 MZN');
      await opened.click('Alterar limites');
      await opened.type('Mínimo por pagamento', '0');
      await submit(opened);
      expect(opened.text()).toContain('Escreva um valor exato acima de zero');
      await opened.type('Mínimo por pagamento', '60 000');
      await submit(opened);
      expect(opened.text()).toContain('O mínimo não pode passar o máximo');
      expect(gateway.changeLimits).not.toHaveBeenCalled();
      await opened.type('Mínimo por pagamento', '10,05');
      await submit(opened);
      expect(gateway.changeLimits).toHaveBeenCalledWith('m1', {
        minAmount: { amount: 1_005, currency: 'MZN' },
        maxAmount: { amount: 5_000_050, currency: 'MZN' },
        dailyAmount: null,
      });
    });

    it('lists the people, and invites an owner', async () => {
      const opened = await open('/merchants/m1');
      expect(opened.text()).toContain('Proprietário');
      await opened.click('Convidar proprietário');
      await opened.type('Nome', 'Rui');
      await opened.type('Email', 'rui@exemplo.co.mz');
      await submit(opened);
      expect(gateway.inviteOwner).toHaveBeenCalledWith('m1', {
        name: 'Rui',
        email: 'rui@exemplo.co.mz',
      });
    });

    it('lets a reader change nothing', async () => {
      const { page, link } = await open('/merchants/m1', ['platform:merchants:read']);
      const names = Array.from(page.querySelectorAll('ds-page-container button'))
        .filter((button) => !button.closest('dialog'))
        .map((button) => button.textContent?.trim());
      expect(names).toEqual([]);
      expect(link('Ver registo de auditoria')).toBeUndefined();
      expect(link('Ver transações')).toBeUndefined();
      expect(link('Ver operadores')).toBeUndefined();
    });

    it('says so when the merchant does not exist', async () => {
      gateway.merchant.mockReturnValue(throwError(() => new ApiError('not-found')));
      const { text, link } = await open('/merchants/none');
      expect(text()).toContain('Não encontrámos');
      expect(link('Ver todos os comerciantes')).toBeDefined();
    });
  });

  it('lists the applications of one merchant', async () => {
    const { text, link } = await open('/applications?merchant=m1');
    expect(gateway.applications).toHaveBeenCalledWith({ merchant: 'm1', limit: 20 });
    expect(text()).toContain('Comerciante: Loja A');
    expect(text()).toContain('Todos os do comerciante');
    expect(link('Loja A')?.getAttribute('href')).toBe('/merchants/m1');
  });

  it('disables an application only after confirming', async () => {
    const { page, click, settle, text } = await open('/applications');
    await click('Desativar Loja online');
    expect(text()).toContain('deixam logo de funcionar');
    expect(gateway.changeApplicationStatus).not.toHaveBeenCalled();
    page.querySelector<HTMLButtonElement>('dialog[open] footer button.danger')?.click();
    await settle();
    expect(gateway.changeApplicationStatus).toHaveBeenCalledWith('a1', 'DISABLED');
    expect(gateway.applications).toHaveBeenCalledTimes(2);
  });
});
