import {
  HttpTestingController,
  TestRequest,
  provideHttpClientTesting,
} from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { Observable, firstValueFrom } from 'rxjs';
import { APP_CONFIG, provideApiClient } from '@alvorpay/shared/services';
import { AuditGateway } from './audit/audit-gateway';
import { BillingGateway } from './billing/billing-gateway';
import { DashboardGateway } from './dashboard/dashboard-gateway';
import { DeliveriesGateway } from './deliveries/deliveries-gateway';
import { MerchantAdministrationGateway } from './merchants/merchant-administration-gateway';
import { MonitoringGateway } from './monitoring/monitoring-gateway';
import { provideHttpAdministration } from './provide-http-administration';
import { ProvidersGateway } from './providers/providers-gateway';
import { ReconciliationGateway } from './reconciliation/reconciliation-gateway';
import { UsersGateway } from './users/users-gateway';

const MERCHANT = { id: 'm1', name: 'Loja A', status: 'ACTIVE' };
const EMPTY = { items: [], nextCursor: null };

describe('the administration over HTTP', () => {
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideApiClient(),
        provideHttpClientTesting(),
        provideHttpAdministration(),
        {
          provide: APP_CONFIG,
          useValue: { environment: 'testing', apiBaseUrl: '/api/v1', demonstration: false },
        },
      ],
    });
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  /** Answers the one request of a call, such as `GET /merchants?limit=20`. */
  async function exchange<T>(
    call: Observable<T>,
    line: string,
    answer: object | null = null,
    body?: object,
  ): Promise<T> {
    const result = firstValueFrom(call, { defaultValue: undefined as T });
    const sent: TestRequest = http.expectOne(() => true);
    const { method, urlWithParams } = sent.request;
    expect(`${method} ${decodeURIComponent(urlWithParams)}`).toBe(
      line.replace(' ', ' /api/v1/admin'),
    );
    if (body) {
      expect(sent.request.body).toEqual(body);
    }
    sent.flush(answer);
    return result;
  }

  describe('merchants', () => {
    const dto = {
      ...MERCHANT,
      verification: 'SUBMITTED',
      verificationNote: null,
      paymentMethods: ['MPESA'],
      currencies: ['MZN'],
      profile: { legalName: 'Loja A, Lda.', isComplete: true },
      limits: { minAmount: null, maxAmount: 5_000, dailyAmount: null },
      createdAt: '2026-03-18T09:30:00Z',
      updatedAt: '2026-03-18T09:30:00Z',
    };

    it('reads them, with limits as money', async () => {
      const gateway = TestBed.inject(MerchantAdministrationGateway);
      const page = await exchange(
        gateway.merchants({ limit: 20, name: 'loja', verification: 'SUBMITTED' }),
        'GET /merchants?limit=20&name=loja&verification=SUBMITTED',
        { items: [dto], nextCursor: 'n' },
      );
      expect(page.nextCursor).toBe('n');
      expect(page.items[0].limits).toEqual({
        minAmount: null,
        maxAmount: { amount: 5_000, currency: 'MZN' },
        dailyAmount: null,
      });
    });

    it('fails on a status that this portal does not know', async () => {
      const gateway = TestBed.inject(MerchantAdministrationGateway);
      await expect(
        exchange(gateway.merchant('m1'), 'GET /merchants/m1', { ...dto, status: 'NEW' }),
      ).rejects.toThrow();
    });

    it('sends every change', async () => {
      const gateway = TestBed.inject(MerchantAdministrationGateway);
      const id = await exchange(
        gateway.register('B'),
        'POST /merchants',
        { id: 'm2' },
        { name: 'B' },
      );
      expect(id).toBe('m2');
      await exchange(gateway.changeStatus('m1', 'SUSPENDED'), 'PUT /merchants/m1/status', null, {
        status: 'SUSPENDED',
      });
      await exchange(
        gateway.changePaymentMethod('m1', 'EMOLA', true),
        'PUT /merchants/m1/payment-methods/EMOLA',
        null,
        { isEnabled: true },
      );
      await exchange(
        gateway.changeLimits('m1', {
          minAmount: null,
          maxAmount: { amount: 1_005, currency: 'MZN' },
          dailyAmount: null,
        }),
        'PUT /merchants/m1/limits',
        null,
        { minAmount: null, maxAmount: 1_005, dailyAmount: null },
      );
      await exchange(
        gateway.decideVerification('m1', false, 'Falta o NUIT'),
        'PUT /merchants/m1/verification',
        null,
        { isAccepted: false, note: 'Falta o NUIT' },
      );
      const person = { name: 'Rui', email: 'rui@exemplo.co.mz' };
      await exchange(
        gateway.inviteOwner('m1', person),
        'POST /merchants/m1/owners',
        { id: 'u' },
        person,
      );
      await exchange(
        gateway.changeApplicationStatus('a1', 'DISABLED'),
        'PUT /applications/a1/status',
        null,
        { status: 'DISABLED' },
      );
    });

    it('reads the applications with their merchant, and the members', async () => {
      const gateway = TestBed.inject(MerchantAdministrationGateway);
      const { items } = await exchange(
        gateway.applications({ limit: 5, merchant: 'm1' }),
        'GET /applications?merchantId=m1&limit=5',
        {
          items: [
            { id: 'a1', name: 'Loja', status: 'ACTIVE', paymentMethods: [], merchant: MERCHANT },
          ],
          nextCursor: null,
        },
      );
      expect(items[0]).toMatchObject({ merchantId: 'm1', merchantName: 'Loja A' });
      const members = await exchange(gateway.members('m1'), 'GET /merchants/m1/members', [
        { userId: 'u1', name: 'Ana', role: 'OWNER', status: 'INVITED' },
      ]);
      expect(members[0]).toMatchObject({ id: 'u1', status: 'INVITED' });
    });
  });

  it('reads the figures of the dashboard, and counts a missing status as none', async () => {
    const gateway = TestBed.inject(DashboardGateway);
    const payments = await exchange(gateway.paymentFigures(), 'GET /dashboard/payments', {
      counts: { SUCCEEDED: 3 },
      methods: [{ method: 'VISA', provider: null }],
    });
    expect(payments.counts).toMatchObject({ SUCCEEDED: 3, FAILED: 0 });
    const billing = await exchange(gateway.billingFigures(), 'GET /dashboard/billing', {
      unpaid: 1,
      unpaidMinorUnits: 116_000,
      currency: 'MZN',
    });
    expect(billing).toEqual({ unpaid: 1, unpaidTotal: { amount: 116_000, currency: 'MZN' } });
    await exchange(gateway.merchantFigures(), 'GET /dashboard/merchants', {});
    await exchange(gateway.reconciliationFigures(), 'GET /dashboard/reconciliation', {});
    await exchange(gateway.webhookFigures(), 'GET /dashboard/webhooks', {});
  });

  it('filters payments, and closes a review', async () => {
    const gateway = TestBed.inject(MonitoringGateway);
    await exchange(
      gateway.payments({
        limit: 20,
        merchant: 'm1',
        reference: 'FT-1',
        method: 'MPESA',
        from: '2026-03-01',
        to: '2026-03-18',
      }),
      'GET /payments?merchantId=m1&merchantReference=FT-1&limit=20&method=MPESA&from=2026-03-01&to=2026-03-18',
      EMPTY,
    );
    await exchange(gateway.openReviews({ limit: 5 }), 'GET /reviews?limit=5', EMPTY);
    await exchange(gateway.closeReview('r1', 'Visto'), 'POST /reviews/r1/closing', null, {
      resolution: 'Visto',
    });
  });

  it('turns a provider off with a note', async () => {
    await exchange(
      TestBed.inject(ProvidersGateway).changeAvailability('MOCK', false, 'Manutenção'),
      'PUT /providers/MOCK/availability',
      null,
      { isEnabled: false, note: 'Manutenção' },
    );
  });

  it('turns the days of the audit log into instants, with the last day included', async () => {
    const result = firstValueFrom(
      TestBed.inject(AuditGateway).entries({
        limit: 20,
        merchant: 'm1',
        from: '2026-03-17',
        to: '2026-03-18',
      }),
    );
    const sent = http.expectOne(({ url }) => url === '/api/v1/admin/audit-entries');
    const instant = (name: string) => new Date(sent.request.params.get(name) ?? '').toISOString();
    expect(sent.request.params.get('merchantId')).toBe('m1');
    // Mozambique is two hours ahead of UTC.
    expect(instant('from')).toBe('2026-03-16T22:00:00.000Z');
    expect(instant('to')).toBe('2026-03-18T22:00:00.000Z');
    sent.flush(EMPTY);
    await result;
  });

  it('compares a day, resolves an item, and keeps an unknown amount apart from zero', async () => {
    const gateway = TestBed.inject(ReconciliationGateway);
    await exchange(
      gateway.requestBatch('MOCK', '2026-03-17'),
      'POST /reconciliation/batches',
      { id: 'b1', status: 'PENDING' },
      { provider: 'MOCK', day: '2026-03-17' },
    );
    const { items } = await exchange(
      gateway.items({ limit: 20, batch: 'b1', openOnly: true }),
      'GET /reconciliation/items?batchId=b1&limit=20&openOnly=true',
      {
        items: [
          {
            id: 'i1',
            kind: 'COLLECTION',
            finding: 'MISSING_AT_PROVIDER',
            expectedMinorUnits: 0,
            expectedCurrency: 'MZN',
            reportedMinorUnits: null,
            reportedCurrency: null,
          },
        ],
        nextCursor: null,
      },
    );
    expect(items[0].expected).toEqual({ amount: 0, currency: 'MZN' });
    expect(items[0].reported).toBeNull();
    await exchange(
      gateway.resolveItem('i1', 'Taxa'),
      'POST /reconciliation/items/i1/resolution',
      null,
      {
        resolution: 'Taxa',
      },
    );
    await exchange(
      gateway.report({ from: '2026-03-01', to: '2026-03-17' }, 'MOCK'),
      'GET /reports/reconciliation?from=2026-03-01&to=2026-03-17&provider=MOCK',
      { containsSimulatedMoney: true, batches: [], totals: [] },
    );
  });

  it('reads and repeats webhook deliveries', async () => {
    const gateway = TestBed.inject(DeliveriesGateway);
    const result = firstValueFrom(
      gateway.deliveries({ limit: 20, merchant: 'm1', status: 'DEAD', event: 'refund.failed' }),
    );
    const sent = http.expectOne(({ url }) => url === '/api/v1/admin/webhook-deliveries');
    expect(sent.request.params.get('merchantId')).toBe('m1');
    expect(sent.request.params.get('status')).toBe('DEAD');
    sent.flush(EMPTY);
    await result;
    await exchange(gateway.retry('d1'), 'POST /webhook-deliveries/d1/retry');
  });

  it('sends the changes to an account', async () => {
    const gateway = TestBed.inject(UsersGateway);
    await exchange(
      gateway.users({ limit: 20, staff: false }),
      'GET /users?limit=20&staff=false',
      EMPTY,
    );
    const person = { name: 'Rui', email: 'rui@exemplo.co.mz', role: 'FINANCE' as const };
    await exchange(gateway.inviteStaff(person), 'POST /users', { id: 'u' }, person);
    await exchange(gateway.changeStaffRole('u', null), 'PUT /users/u/staff-role', null, {
      role: null,
    });
    await exchange(gateway.changeUserStatus('u', 'DISABLED'), 'PUT /users/u/status', null, {
      status: 'DISABLED',
    });
    await exchange(gateway.resetSecondFactor('u'), 'DELETE /users/u/second-factor');
    await exchange(gateway.roles(), 'GET /roles', []);
  });

  describe('billing', () => {
    it('sends amounts in minor units', async () => {
      const gateway = TestBed.inject(BillingGateway);
      const plan = {
        code: 'PRO',
        name: 'Pro',
        description: null,
        interval: 'MONTHLY' as const,
        priceMinorUnits: 250_050,
        taxMinorUnits: 0,
      };
      await exchange(gateway.createPlan(plan), 'POST /billing/plans', { id: 'p' }, plan);
      await exchange(gateway.retirePlan('p'), 'POST /billing/plans/p/retirement');
      await exchange(
        gateway.startSubscription('m1', 'p', '2026-03-01'),
        'POST /billing/subscriptions',
        { id: 's' },
        { merchantId: 'm1', planId: 'p', startsOn: '2026-03-01' },
      );
      await exchange(gateway.cancelSubscription('s'), 'POST /billing/subscriptions/s/cancellation');
    });

    it('takes an invoice through its life', async () => {
      const gateway = TestBed.inject(BillingGateway);
      const id = await exchange(
        gateway.draftInvoice('m1', { from: '2026-03-01', to: '2026-04-01' }),
        'POST /billing/invoices',
        { id: 'i1' },
        { merchantId: 'm1', periodStart: '2026-03-01', periodEnd: '2026-04-01' },
      );
      expect(id).toBe('i1');
      const line = { description: 'x', quantity: 2, unitPriceMinorUnits: 5, taxMinorUnits: 1 };
      await exchange(
        gateway.addInvoiceLine('i1', line),
        'POST /billing/invoices/i1/lines',
        null,
        line,
      );
      await exchange(
        gateway.issueInvoice('i1', '2026-04-15'),
        'POST /billing/invoices/i1/issue',
        null,
        {
          dueOn: '2026-04-15',
        },
      );
      await exchange(
        gateway.markInvoicePaid('i1', 'TRF'),
        'POST /billing/invoices/i1/payment',
        null,
        {
          note: 'TRF',
        },
      );
      await exchange(
        gateway.cancelInvoice('i1', 'x'),
        'POST /billing/invoices/i1/cancellation',
        null,
        {
          note: 'x',
        },
      );
    });

    it('reads an invoice with its lines and history', async () => {
      const invoice = await exchange(
        TestBed.inject(BillingGateway).invoice('i1'),
        'GET /billing/invoices/i1',
        {
          merchant: MERCHANT,
          details: {
            invoice: {
              id: 'i1',
              status: 'DRAFT',
              currency: 'MZN',
              netMinorUnits: 10,
              taxMinorUnits: 1,
              totalMinorUnits: 11,
            },
            lines: [
              {
                description: 'x',
                quantity: 2,
                unitPriceMinorUnits: 5,
                netMinorUnits: 10,
                taxMinorUnits: 1,
              },
            ],
          },
          history: [{ status: 'DRAFT', note: null, actor: 'user:u' }],
        },
      );
      expect(invoice.total).toEqual({ amount: 11, currency: 'MZN' });
      expect(invoice.lines[0].unitPrice).toEqual({ amount: 5, currency: 'MZN' });
      expect(invoice.merchant).toEqual(MERCHANT);
    });
  });
});
