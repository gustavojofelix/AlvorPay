import { TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { of, throwError } from 'rxjs';
import { Merchant, MerchantAdministrationGateway } from '@alvorpay/administration';
import { openPage } from '@alvorpay/applications/testing';
import { ApiError } from '@alvorpay/shared/models';
import { MERCHANT_MANAGEMENT_ROUTES } from './merchant-management.routes';

const MERCHANT: Merchant = {
  id: 'm1',
  name: 'Loja A',
  status: 'ACTIVE',
  paymentMethods: ['MPESA'],
  createdAt: '2026-03-18T09:30:00Z',
  updatedAt: '2026-03-18T09:31:00Z',
};
const APPLICATION = {
  id: 'a1',
  merchantId: 'm1',
  merchantName: 'Loja A',
  name: 'Loja online',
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
    applications: vi.fn(),
    registerApplication: vi.fn(),
  };
  const open = (url: string) =>
    openPage(MERCHANT_MANAGEMENT_ROUTES, url, [
      { provide: MerchantAdministrationGateway, useValue: gateway },
    ]);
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
    expect(text()).toContain('Só um comerciante: Loja A');
    expect(link('Loja A')?.getAttribute('href')).toBe('/merchants/m1');
  });
});
