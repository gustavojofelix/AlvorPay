import { TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { of, throwError } from 'rxjs';
import {
  AuditGateway,
  DashboardGateway,
  DeliveriesGateway,
  MerchantAdministrationGateway,
  MonitoringGateway,
  PaymentProvider,
  ProvidersGateway,
  UsersGateway,
} from '@alvorpay/administration';
import { openPage } from '@alvorpay/applications/testing';
import { Permission } from '@alvorpay/authentication';
import { PAYMENT_STATUSES } from '@alvorpay/payments';
import { ApiError } from '@alvorpay/shared/models';
import { OPERATIONS_ROUTES } from './operations.routes';
import { PAYMENT, PAYMENT_DETAILS, REVIEW, signedInStaff } from './testing';

const NONE = { items: [], nextCursor: null };
const COUNTS = Object.fromEntries(PAYMENT_STATUSES.map((status) => [status, 0]));
const MOCK: PaymentProvider = {
  code: 'MOCK',
  name: 'Mock provider',
  readiness: 'SIMULATION_ONLY',
  note: 'Moves no money.',
  isConfigured: true,
  isEnabled: true,
  disabledReason: null,
  plannedMethods: [],
  routedMethods: ['MPESA'],
  capabilities: {
    statusQuery: true,
    cancellation: true,
    fullRefund: true,
    partialRefund: true,
    callbacks: true,
    statements: true,
  },
  health: 'HEALTHY',
  lastAnswerAt: null,
  lastFaultAt: null,
};
const MPESA: PaymentProvider = {
  ...MOCK,
  code: 'MPESA',
  name: 'M-Pesa',
  readiness: 'NOT_IMPLEMENTED',
  note: 'Waits for a contract.',
  isConfigured: false,
  plannedMethods: ['MPESA'],
  routedMethods: [],
  capabilities: null,
  health: 'UNKNOWN',
};

describe('operations pages', () => {
  const dashboard = {
    paymentFigures: vi.fn(),
    merchantFigures: vi.fn(),
    reconciliationFigures: vi.fn(),
    webhookFigures: vi.fn(),
    billingFigures: vi.fn(),
  };
  const monitoring = {
    payments: vi.fn(),
    payment: vi.fn(),
    openReviews: vi.fn(),
    closeReview: vi.fn(),
  };
  const providers = { providers: vi.fn(), changeAvailability: vi.fn() };
  const audit = { entries: vi.fn() };
  const deliveries = { deliveries: vi.fn(), delivery: vi.fn(), retry: vi.fn() };
  const users = {
    users: vi.fn(),
    inviteStaff: vi.fn(),
    changeStaffRole: vi.fn(),
    changeUserStatus: vi.fn(),
    resetSecondFactor: vi.fn(),
    roles: vi.fn(),
  };
  const merchants = { merchant: vi.fn(), merchants: vi.fn() };

  const open = (url: string, permissions?: readonly Permission[]) =>
    openPage(OPERATIONS_ROUTES, url, [
      signedInStaff(permissions),
      { provide: DashboardGateway, useValue: dashboard },
      { provide: MonitoringGateway, useValue: monitoring },
      { provide: ProvidersGateway, useValue: providers },
      { provide: AuditGateway, useValue: audit },
      { provide: DeliveriesGateway, useValue: deliveries },
      { provide: UsersGateway, useValue: users },
      { provide: MerchantAdministrationGateway, useValue: merchants },
    ]);
  const url = () => TestBed.inject(Router).url;
  /** A button in the dialog that is open. */
  const answer = async (
    { page, settle }: { page: HTMLElement; settle: () => Promise<void> },
    name: string,
  ) => {
    const button = Array.from(
      page.querySelectorAll<HTMLButtonElement>('dialog[open] footer button'),
    ).find((candidate) => candidate.textContent?.trim() === name);
    if (!button) {
      throw new Error(`No open dialog has a button "${name}".`);
    }
    button.click();
    await settle();
  };

  beforeEach(() => {
    dashboard.paymentFigures.mockReset().mockReturnValue(
      of({
        days: 30,
        counts: { ...COUNTS, SUCCEEDED: 9, FAILED: 1, PROCESSING: 4 },
        collected: { amount: 125_050, currency: 'MZN' },
        refunded: { amount: 0, currency: 'MZN' },
        openReviews: 2,
        openRefunds: 0,
        methods: [
          {
            method: 'MPESA',
            provider: 'MOCK',
            statusQuery: true,
            succeeded: 9,
            failed: 1,
            open: 4,
          },
          {
            method: 'VISA',
            provider: null,
            statusQuery: false,
            succeeded: 0,
            failed: 0,
            open: 0,
          },
        ],
      }),
    );
    dashboard.merchantFigures
      .mockReset()
      .mockReturnValue(of({ active: 6, suspended: 1, awaitingVerification: 2 }));
    dashboard.reconciliationFigures
      .mockReset()
      .mockReturnValue(of({ openDiscrepancies: 3, failedDays: 0, lastCompletedAt: null }));
    dashboard.webhookFigures.mockReset().mockReturnValue(
      of({
        activeWebhooks: 5,
        pendingDeliveries: 0,
        deadDeliveries: 7,
        mostOverdueSeconds: 0,
      }),
    );
    dashboard.billingFigures.mockReset().mockReturnValue(
      of({
        activeSubscriptions: 1,
        drafts: 1,
        unpaid: 1,
        overdue: 0,
        unpaidTotal: { amount: 116_000, currency: 'MZN' },
      }),
    );
    monitoring.payments.mockReset().mockReturnValue(of({ items: [PAYMENT], nextCursor: null }));
    monitoring.payment.mockReset().mockReturnValue(of(PAYMENT_DETAILS));
    monitoring.openReviews.mockReset().mockReturnValue(of({ items: [REVIEW], nextCursor: null }));
    monitoring.closeReview.mockReset().mockReturnValue(of(undefined));
    providers.providers.mockReset().mockReturnValue(of([MOCK, MPESA]));
    providers.changeAvailability.mockReset().mockReturnValue(of(undefined));
    audit.entries.mockReset().mockReturnValue(of(NONE));
    for (const mock of [...Object.values(deliveries), ...Object.values(users)]) {
      mock.mockReset().mockReturnValue(of(undefined));
    }
    merchants.merchant.mockReset().mockReturnValue(of({ id: 'm1', name: 'Loja A' }));
  });

  describe('dashboard', () => {
    it('shows the figures of every area, the reviews and the latest payments', async () => {
      const { text, link } = await open('/dashboard');
      expect(text()).toContain('Taxa de sucesso 90%');
      expect(text()).toContain('Pagamentos em curso 4');
      expect(text()).toMatch(/Discrepâncias por resolver ?3/);
      expect(text()).toMatch(/Não entregues ?7/);
      expect(text()).toContain('1 160,00 MZN');
      expect(text()).toContain('Contradiz o estado final');
      expect(link('FT-1042')?.getAttribute('href')).toBe('/transactions/p1');
    });

    it('keeps the other parts when one fails', async () => {
      dashboard.paymentFigures.mockReturnValue(throwError(() => new ApiError('unavailable')));
      dashboard.billingFigures.mockReturnValue(throwError(() => new ApiError('forbidden')));
      const { text } = await open('/dashboard');
      expect(text()).toContain('temporariamente indisponível');
      expect(text()).toContain('Não tem permissão');
      expect(text()).toMatch(/Discrepâncias por resolver ?3/);
      expect(text()).toContain('Loja A');
    });

    it('neither asks for nor shows the areas that the person may not see', async () => {
      const { text, link } = await open('/dashboard', ['platform:dashboard:read']);
      expect(text()).toContain('Taxa de sucesso 90%');
      expect(text()).not.toContain('Reconciliação');
      expect(text()).not.toContain('Faturação');
      expect(link('Ver operadores')).toBeUndefined();
      expect(dashboard.reconciliationFigures).not.toHaveBeenCalled();
      expect(dashboard.billingFigures).not.toHaveBeenCalled();
      expect(monitoring.payments).not.toHaveBeenCalled();
      expect(monitoring.openReviews).not.toHaveBeenCalled();
    });

    it('says so when nothing needs a person', async () => {
      monitoring.openReviews.mockReturnValue(of(NONE));
      expect((await open('/dashboard')).text()).toContain('Nenhum pagamento precisa de revisão');
    });
  });

  describe('transactions', () => {
    it('shows the merchant of each payment', async () => {
      const { text } = await open('/transactions');
      expect(text()).toContain('Loja A');
      expect(text()).toContain('1 250,50 MZN');
    });

    it('combines the filters of the address, and ignores an unknown status', async () => {
      const { page, click } = await open(
        '/transactions?merchant=m1&status=NOPE&method=EMOLA&from=2026-03-01&to=2026-03-18&cursor=c1',
      );
      expect(monitoring.payments).toHaveBeenLastCalledWith({
        merchant: 'm1',
        method: 'EMOLA',
        from: '2026-03-01',
        to: '2026-03-18',
        limit: 20,
        cursor: 'c1',
      });
      const search = page.querySelector<HTMLInputElement>('input[type=search]');
      if (search) {
        search.value = ' FT-1 ';
        search.dispatchEvent(new Event('input'));
      }
      await click('Pesquisar');
      expect(url()).toContain('reference=FT-1');
      expect(url()).toContain('merchant=m1');
      expect(url()).not.toContain('cursor');
    });

    it('explains an empty result', async () => {
      monitoring.payments.mockReturnValue(of(NONE));
      const { text, link } = await open('/transactions?reference=X');
      expect(text()).toContain('Nenhum pagamento com estes filtros');
      expect(link('Limpar filtros')?.getAttribute('href')).toBe('/transactions');
    });
  });

  describe('payment', () => {
    it('shows the provider, the events and the refunds', async () => {
      monitoring.payment.mockReturnValue(
        of({
          ...PAYMENT_DETAILS,
          events: [
            {
              status: 'EXPIRED',
              source: 'CALLBACK',
              reason: 'No answer from the customer',
              occurredAt: PAYMENT.updatedAt,
            },
          ],
          refunds: [
            {
              id: 'f1',
              paymentId: 'p1',
              amount: { amount: 5_005, currency: 'MZN' },
              reason: 'Engano',
              status: 'SUCCEEDED',
              failureReason: null,
              providerReference: null,
              createdAt: PAYMENT.updatedAt,
              updatedAt: PAYMENT.updatedAt,
            },
          ],
        }),
      );
      const { text } = await open('/transactions/p1');
      expect(text()).toContain('Simulado');
      expect(text()).toContain('No answer from the customer');
      expect(text()).toContain('50,05 MZN');
    });

    it('closes a review with an explanation, then reads the payment again', async () => {
      const { type, click, text } = await open('/transactions/p1');
      await click('Fechar revisão');
      expect(text()).toContain('Escreva entre 1 e 1000 caracteres');
      expect(monitoring.closeReview).not.toHaveBeenCalled();

      monitoring.payment.mockReturnValue(
        of({
          ...PAYMENT_DETAILS,
          reviews: [{ ...REVIEW, closedAt: '2026-03-18T12:00:00Z', resolution: 'Reembolsado' }],
        }),
      );
      await type('Conclusão', ' Reembolsado ');
      await click('Fechar revisão');
      expect(monitoring.closeReview).toHaveBeenCalledWith('r1', 'Reembolsado');
      expect(text()).toContain('Fechada em');
    });

    it('cannot close a review while the outcome is unknown', async () => {
      monitoring.payment.mockReturnValue(of({ ...PAYMENT_DETAILS, status: 'PROCESSING' }));
      const { button, text } = await open('/transactions/p1');
      expect(button('Fechar revisão')).toBeUndefined();
      expect(text()).toContain('O cliente pode já ter pago');
      expect(text()).toContain('quando o pagamento tiver um estado final');
    });

    it('offers no closing to someone who may only read', async () => {
      const { button, text } = await open('/transactions/p1', ['platform:payments:read']);
      expect(text()).toContain('Contradiz o estado final');
      expect(button('Fechar revisão')).toBeUndefined();
    });

    it('explains why closing failed, and keeps the text', async () => {
      monitoring.closeReview.mockReturnValue(throwError(() => new ApiError('conflict')));
      const { page, type, click, text } = await open('/transactions/p1');
      await type('Conclusão', 'Reembolsado');
      await click('Fechar revisão');
      expect(text()).toContain('Os dados foram alterados entretanto');
      expect(page.querySelector('textarea')?.value).toBe('Reembolsado');
    });
  });

  describe('providers', () => {
    it('says that no real provider is connected, and labels the simulated one', async () => {
      const { text } = await open('/providers');
      expect(text()).toContain('Nenhum operador real está ligado');
      expect(text()).toContain('Simulado');
      expect(text()).toContain('Por integrar');
      expect(text()).toContain('Nada verificado');
    });

    it('turns a provider off only with a reason', async () => {
      const opened = await open('/providers');
      await opened.click('Desligar');
      await answer(opened, 'Desligar');
      expect(providers.changeAvailability).not.toHaveBeenCalled();
      await opened.type('Motivo', ' Manutenção ');
      await answer(opened, 'Desligar');
      expect(providers.changeAvailability).toHaveBeenCalledWith('MOCK', false, 'Manutenção');
    });

    it('offers no change to someone who may only read', async () => {
      const { button } = await open('/providers', ['platform:providers:read']);
      expect(button('Desligar')).toBeUndefined();
    });
  });

  describe('webhook deliveries', () => {
    const DELIVERY = {
      id: 'd1',
      merchant: { id: 'm1', name: 'Loja A', status: 'ACTIVE' },
      webhookId: 'w1',
      eventId: 'e1',
      eventType: 'payment.succeeded',
      paymentId: 'p1',
      refundId: null,
      status: 'DEAD',
      attemptCount: 8,
      createdAt: PAYMENT.createdAt,
      nextAttemptAt: null,
      finishedAt: PAYMENT.updatedAt,
      url: 'https://loja.example/webhooks',
      payload: '{"id":"e1"}',
      attempts: [
        {
          id: 't1',
          startedAt: PAYMENT.createdAt,
          durationMilliseconds: 120,
          responseStatus: 500,
          responseBody: 'broken',
          error: null,
        },
      ],
    };

    beforeEach(() => {
      deliveries.deliveries.mockReturnValue(of({ items: [DELIVERY], nextCursor: null }));
      deliveries.delivery.mockReturnValue(of(DELIVERY));
    });

    it('filters the list by the address', async () => {
      const { link, text } = await open(
        '/webhook-deliveries?status=DEAD&merchant=m1&event=payment.succeeded&payment=p1',
      );
      expect(deliveries.deliveries).toHaveBeenCalledWith({
        status: 'DEAD',
        merchant: 'm1',
        event: 'payment.succeeded',
        payment: 'p1',
        limit: 20,
      });
      expect(text()).toContain('Loja A');
      expect(link('payment.succeeded')?.getAttribute('href')).toBe('/webhook-deliveries/d1');
    });

    it('shows the attempts, and sends again when asked', async () => {
      const opened = await open('/webhook-deliveries/d1');
      expect(opened.text()).toContain('500');
      expect(opened.text()).toContain('https://loja.example/webhooks');
      await opened.click('Enviar novamente');
      await answer(opened, 'Enviar novamente');
      expect(deliveries.retry).toHaveBeenCalledWith('d1');
    });

    it('offers no sending to someone who may only read', async () => {
      const { button } = await open('/webhook-deliveries/d1', ['platform:webhooks:read']);
      expect(button('Enviar novamente')).toBeUndefined();
    });
  });

  describe('users', () => {
    const account = (id: string, name: string, staffRole: string | null) => ({
      id,
      name,
      email: `${id}@exemplo.co.mz`,
      status: 'ACTIVE',
      staffRole,
      hasSecondFactor: true,
      createdAt: PAYMENT.createdAt,
    });

    beforeEach(() => {
      users.users.mockReturnValue(
        of({
          items: [
            account('u', 'Ana', 'ADMINISTRATOR'),
            account('u2', 'Rui', 'SUPPORT'),
            account('u3', 'Eva', null),
          ],
          nextCursor: null,
        }),
      );
    });

    it('searches by email and by staff, from the address', async () => {
      await open('/users?email=u2@exemplo.co.mz&staff=no');
      expect(users.users).toHaveBeenLastCalledWith({
        email: 'u2@exemplo.co.mz',
        staff: false,
        limit: 20,
      });
    });

    it('changes nobody’s own account', async () => {
      const { button, text } = await open('/users');
      expect(text()).toContain('A sua conta');
      expect(button('Gerir Ana')).toBeUndefined();
      expect(button('Gerir Rui')).toBeDefined();
    });

    it('changes a role only after confirming', async () => {
      const opened = await open('/users');
      await opened.click('Gerir Rui');
      await opened.type('Função na equipa', 'FINANCE');
      await opened.click('Mudar função');
      expect(opened.text()).toContain('A nova função é Finanças');
      expect(users.changeStaffRole).not.toHaveBeenCalled();
      await answer(opened, 'Mudar função');
      expect(users.changeStaffRole).toHaveBeenCalledWith('u2', 'FINANCE');
      expect(opened.page.querySelector('dialog[open]')).toBeNull();
    });

    it('disables an account, and explains a refusal', async () => {
      users.changeUserStatus.mockReturnValue(
        throwError(() => new ApiError('conflict', 'LAST_ADMINISTRATOR')),
      );
      const opened = await open('/users');
      await opened.click('Gerir Eva');
      expect(opened.button('Mudar função')).toBeUndefined();
      await opened.click('Desativar conta');
      expect(opened.text()).toContain('Todas as sessões da pessoa terminam agora');
      await answer(opened, 'Desativar conta');
      expect(users.changeUserStatus).toHaveBeenCalledWith('u3', 'DISABLED');
      expect(opened.text()).toContain('pelo menos um administrador ativo');
    });

    it('invites someone to the team', async () => {
      const opened = await open('/users');
      await opened.click('Convidar pessoa');
      await opened.type('Nome', ' Zita ');
      await opened.type('Email', 'nada');
      await opened.page
        .querySelector('dialog[open] form')
        ?.dispatchEvent(new Event('submit', { cancelable: true }));
      await opened.settle();
      expect(opened.text()).toContain('Escreva um email válido');
      expect(users.inviteStaff).not.toHaveBeenCalled();
    });

    it('offers nothing to change to someone who may only read', async () => {
      const { button } = await open('/users', ['platform:users:read']);
      expect(button('Convidar pessoa')).toBeUndefined();
      expect(button('Gerir')).toBeUndefined();
    });

    it('lists what each role may do, also when a permission is new', async () => {
      users.roles.mockReturnValue(
        of([
          {
            kind: 'STAFF',
            name: 'SUPPORT',
            permissions: ['platform:payments:read', 'platform:new:read'],
          },
        ]),
      );
      const { text } = await open('/users/roles');
      expect(text()).toContain('Apoio');
      expect(text()).toContain('Ver pagamentos');
      expect(text()).toContain('platform:new:read');
    });
  });

  describe('audit log', () => {
    const ENTRY = {
      id: 'a1',
      occurredAt: '2026-03-18T09:30:00Z',
      merchant: { id: 'm1', name: null },
      actor: 'user:u2',
      origin: 'portal',
      action: 'merchant.suspended',
      resourceType: 'merchant',
      resourceId: 'm1',
      ipAddress: '10.0.0.7',
      correlationId: 'c-1',
      details: { reason: 'Fraud' },
    };

    beforeEach(() => audit.entries.mockReturnValue(of({ items: [ENTRY], nextCursor: null })));

    it('uses every filter of the address', async () => {
      const filter = {
        merchant: 'm1',
        action: 'merchant.suspended',
        actor: 'user:u2',
        resourceType: 'merchant',
        resourceId: 'm1',
        from: '2026-03-01',
        to: '2026-03-18',
      };
      const { text, type, click } = await open(`/audit-logs?${new URLSearchParams(filter)}`);
      expect(audit.entries).toHaveBeenCalledWith({ ...filter, limit: 20 });
      expect(text()).toContain('Comerciante suspenso');
      await type('Quem', '');
      await click('Aplicar');
      expect(audit.entries.mock.lastCall?.[0].actor).toBeUndefined();
      expect(audit.entries.mock.lastCall?.[0].from).toBe('2026-03-01');
    });

    it('shows everything that was recorded about an action', async () => {
      const { click, text } = await open('/audit-logs');
      expect(text()).not.toContain('10.0.0.7');
      await click('Detalhes: Comerciante suspenso');
      expect(text()).toContain('10.0.0.7');
      expect(text()).toContain('c-1');
      expect(text()).toContain('Fraud');
    });
  });

  it('opens the next page of reviews', async () => {
    monitoring.openReviews.mockReturnValue(of({ items: [REVIEW], nextCursor: 'r1' }));
    const { click } = await open('/reviews');
    await click('Página seguinte');
    expect(url()).toBe('/reviews?cursor=r1');
  });
});
