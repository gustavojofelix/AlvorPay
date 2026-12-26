import { TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { of, throwError } from 'rxjs';
import {
  BillingGateway,
  InvoiceDetails,
  MerchantAdministrationGateway,
  Plan,
  Subscription,
} from '@alvorpay/administration';
import { openPage } from '@alvorpay/applications/testing';
import { AuthenticationGateway, Permission } from '@alvorpay/authentication';
import { sessionOf, staffAccess } from '@alvorpay/authentication/testing';
import { ApiError } from '@alvorpay/shared/models';
import { BILLING_ROUTES } from './billing.routes';

const money = (amount: number) => ({ amount, currency: 'MZN' });
const MERCHANT = { id: 'm1', name: 'Loja A', status: 'ACTIVE' as const };
const PLAN: Plan = {
  id: 'p1',
  code: 'BASE',
  name: 'Base',
  description: null,
  interval: 'MONTHLY',
  price: money(100_000),
  tax: money(16_000),
  isRetired: false,
  createdAt: '2026-01-05T08:00:00Z',
};
const SUBSCRIPTION: Subscription = {
  id: 's1',
  merchant: MERCHANT,
  plan: PLAN,
  status: 'ACTIVE',
  startsOn: '2026-01-05',
  nextInvoiceOn: '2026-04-05',
  endsOn: null,
  createdAt: '2026-01-05T08:00:00Z',
  cancelledAt: null,
};
const DRAFT: InvoiceDetails = {
  id: 'i1',
  merchant: MERCHANT,
  number: null,
  status: 'DRAFT',
  subscriptionId: null,
  periodStart: '2026-03-01',
  periodEnd: '2026-04-01',
  dueOn: null,
  net: money(100_000),
  tax: money(16_000),
  total: money(116_000),
  createdAt: '2026-03-01T08:00:00Z',
  issuedAt: null,
  lines: [
    {
      description: 'Plano Base',
      quantity: 1,
      unitPrice: money(100_000),
      net: money(100_000),
      tax: money(16_000),
    },
  ],
  history: [{ status: 'DRAFT', note: null, actor: 'user:u', occurredAt: '2026-03-01T08:00:00Z' }],
};
const ISSUED: InvoiceDetails = { ...DRAFT, status: 'ISSUED', number: 'AP-1', dueOn: '2026-04-15' };

describe('billing pages', () => {
  const gateway = {
    plans: vi.fn(),
    createPlan: vi.fn(),
    retirePlan: vi.fn(),
    subscriptions: vi.fn(),
    startSubscription: vi.fn(),
    cancelSubscription: vi.fn(),
    invoices: vi.fn(),
    invoice: vi.fn(),
    draftInvoice: vi.fn(),
    addInvoiceLine: vi.fn(),
    issueInvoice: vi.fn(),
    markInvoicePaid: vi.fn(),
    cancelInvoice: vi.fn(),
  };
  const merchants = {
    merchants: () => of({ items: [MERCHANT], nextCursor: null }),
    merchant: () => of(MERCHANT),
  };
  const open = (url: string, permissions?: readonly Permission[]) => {
    const staff = permissions ? staffAccess({ permissions }) : staffAccess();
    return openPage(BILLING_ROUTES, url, [
      {
        provide: AuthenticationGateway,
        useValue: { signIn: () => of(sessionOf({ staff, merchants: [] })) },
      },
      { provide: BillingGateway, useValue: gateway },
      { provide: MerchantAdministrationGateway, useValue: merchants },
    ]);
  };
  type Opened = Awaited<ReturnType<typeof open>>;
  /** A date picker takes the value once the browser reports a change. */
  const chooseDay = async (opened: Opened, label: string, day: string) => {
    await opened.type(label, day);
    opened.page
      .querySelectorAll('input[type=date]')
      .forEach((control) => control.dispatchEvent(new Event('change')));
    await opened.settle();
  };
  const submit = async ({ page, settle }: Opened) => {
    page
      .querySelector('dialog[open] form')
      ?.dispatchEvent(new Event('submit', { cancelable: true }));
    await settle();
  };
  const answer = async ({ page, settle }: Opened, name: string) => {
    Array.from(page.querySelectorAll<HTMLButtonElement>('dialog[open] footer button'))
      .find((button) => button.textContent?.trim() === name)
      ?.click();
    await settle();
  };

  beforeEach(() => {
    for (const mock of Object.values(gateway)) {
      mock.mockReset().mockReturnValue(of(undefined));
    }
    gateway.plans.mockReturnValue(of([PLAN]));
    gateway.subscriptions.mockReturnValue(of({ items: [SUBSCRIPTION], nextCursor: null }));
    gateway.invoices.mockReturnValue(of({ items: [ISSUED], nextCursor: null }));
    gateway.invoice.mockReturnValue(of(DRAFT));
    gateway.draftInvoice.mockReturnValue(of('i1'));
  });

  describe('invoices', () => {
    it('filters by the address, and says that nothing is collected', async () => {
      const { text, link } = await open('/billing?status=ISSUED&merchant=m1');
      expect(gateway.invoices).toHaveBeenCalledWith({
        status: 'ISSUED',
        merchant: 'm1',
        limit: 20,
      });
      expect(text()).toContain('O AlvorPay não cobra este dinheiro nem o movimenta');
      expect(text()).toContain('1 160,00 MZN');
      expect(link('AP-1')?.getAttribute('href')).toBe('/billing/invoices/i1');
    });

    it('drafts one for a period whose last day still counts', async () => {
      const opened = await open('/billing');
      await opened.click('Criar fatura');
      await chooseDay(opened, 'Primeiro dia', '2026-03-01');
      await chooseDay(opened, 'Último dia', '2026-02-01');
      await submit(opened);
      expect(opened.text()).toContain('Escolha um comerciante.');
      await opened.click('Comerciante: Escolher');
      await opened.click('Loja A');
      await submit(opened);
      expect(opened.text()).toContain('O último dia não pode ser anterior');
      expect(gateway.draftInvoice).not.toHaveBeenCalled();
      await chooseDay(opened, 'Último dia', '2026-03-31');
      await submit(opened);
      expect(gateway.draftInvoice).toHaveBeenCalledWith('m1', {
        from: '2026-03-01',
        to: '2026-04-01',
      });
      expect(TestBed.inject(Router).url).toBe('/billing/invoices/i1');
    });

    it('lets a reader change nothing', async () => {
      const list = await open('/billing', ['platform:billing:read']);
      expect(list.button('Criar fatura')).toBeUndefined();
      TestBed.resetTestingModule();
      const { button, text } = await open('/billing/invoices/i1', ['platform:billing:read']);
      expect(text()).toContain('Plano Base');
      for (const name of ['Emitir', 'Anular fatura', 'Juntar linha']) {
        expect(button(name)).toBeUndefined();
      }
    });
  });

  describe('invoice', () => {
    it('takes exact amounts, and refuses what would need rounding', async () => {
      const opened = await open('/billing/invoices/i1');
      await opened.click('Juntar linha');
      await opened.type('Descrição', 'Apoio');
      await opened.type('Quantidade', '2');
      await opened.type('Preço unitário', '1,005');
      await opened.type('Imposto da linha', '0');
      await submit(opened);
      expect(opened.text()).toContain('duas casas decimais no máximo');
      expect(gateway.addInvoiceLine).not.toHaveBeenCalled();
      await opened.type('Preço unitário', '1 250,50');
      await submit(opened);
      expect(gateway.addInvoiceLine).toHaveBeenCalledWith('i1', {
        description: 'Apoio',
        quantity: 2,
        unitPriceMinorUnits: 125_050,
        taxMinorUnits: 0,
      });
    });

    it('issues a draft only after confirming, with a due date', async () => {
      const opened = await open('/billing/invoices/i1');
      await opened.click('Emitir');
      expect(opened.text()).toContain('O total é 1 160,00 MZN');
      await chooseDay(opened, 'Data de vencimento', '2020-01-01');
      await answer(opened, 'Emitir');
      expect(gateway.issueInvoice).not.toHaveBeenCalled();
      await chooseDay(opened, 'Data de vencimento', '2999-01-01');
      await answer(opened, 'Emitir');
      expect(gateway.issueInvoice).toHaveBeenCalledWith('i1', '2999-01-01');
    });

    it('cannot issue a draft without lines', async () => {
      gateway.invoice.mockReturnValue(of({ ...DRAFT, lines: [] }));
      const { button, text } = await open('/billing/invoices/i1');
      expect(button('Emitir')).toBeUndefined();
      expect(text()).toContain('Ainda não há linhas');
    });

    it('marks as paid only with a note, and shows a refusal', async () => {
      gateway.invoice.mockReturnValue(of(ISSUED));
      gateway.markInvoicePaid.mockReturnValue(
        throwError(() => new ApiError('conflict', 'INVOICE_NOT_ISSUED')),
      );
      const opened = await open('/billing/invoices/i1');
      expect(opened.button('Juntar linha')).toBeUndefined();
      await opened.click('Marcar como paga');
      expect(opened.text()).toContain('O AlvorPay não verifica nem cobra este dinheiro');
      await answer(opened, 'Marcar como paga');
      expect(gateway.markInvoicePaid).not.toHaveBeenCalled();
      await opened.type('Como foi paga', 'TRF 12');
      await submit(opened);
      expect(gateway.markInvoicePaid).toHaveBeenCalledWith('i1', 'TRF 12');
      expect(opened.text()).toContain('Esta fatura não está por pagar');
    });

    it('offers nothing for a finished invoice', async () => {
      gateway.invoice.mockReturnValue(of({ ...ISSUED, status: 'PAID' }));
      const { button } = await open('/billing/invoices/i1');
      expect(button('Marcar como paga')).toBeUndefined();
      expect(button('Anular fatura')).toBeUndefined();
    });
  });

  it('starts and cancels a subscription', async () => {
    const opened = await open('/billing/subscriptions?active=yes');
    expect(gateway.subscriptions).toHaveBeenCalledWith({ activeOnly: true, limit: 20 });
    await opened.click('Cancelar subscrição de Loja A');
    expect(gateway.cancelSubscription).not.toHaveBeenCalled();
    await answer(opened, 'Cancelar subscrição');
    expect(gateway.cancelSubscription).toHaveBeenCalledWith('s1');

    await opened.click('Iniciar subscrição');
    await opened.click('Comerciante: Escolher');
    Array.from(opened.page.querySelectorAll<HTMLButtonElement>('dialog[open] button'))
      .filter((button) => button.textContent?.trim().startsWith('Loja A'))
      .at(-1)
      ?.click();
    await opened.settle();
    await opened.type('Plano', 'p1');
    await chooseDay(opened, 'Primeiro dia', '2999-01-01');
    await submit(opened);
    expect(gateway.startSubscription).toHaveBeenCalledWith('m1', 'p1', '2999-01-01');
  });

  it('creates and retires a plan', async () => {
    const opened = await open('/billing/plans');
    await opened.click('Criar plano');
    await opened.type('Código', 'pro');
    await opened.type('Nome', 'Pro');
    await opened.type('Preço de um período', '2500');
    await opened.type('Imposto de um período', '400,00');
    await submit(opened);
    expect(opened.text()).toContain('Use só letras maiúsculas');
    await opened.type('Código', 'PRO');
    await submit(opened);
    expect(gateway.createPlan).toHaveBeenCalledWith({
      code: 'PRO',
      name: 'Pro',
      description: null,
      interval: 'MONTHLY',
      priceMinorUnits: 250_000,
      taxMinorUnits: 40_000,
    });
    await opened.click('Retirar Base');
    expect(gateway.retirePlan).not.toHaveBeenCalled();
    await answer(opened, 'Retirar');
    expect(gateway.retirePlan).toHaveBeenCalledWith('p1');
  });
});
