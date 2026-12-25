import { TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { of, throwError } from 'rxjs';
import { AuditGateway, MonitoringGateway } from '@alvorpay/administration';
import { openPage } from '@alvorpay/applications/testing';
import { PAYMENT_STATUSES } from '@alvorpay/payments';
import { ApiError } from '@alvorpay/shared/models';
import { OPERATIONS_ROUTES } from './operations.routes';
import { PAYMENT, REVIEW } from './testing';

const NONE = { items: [], nextCursor: null };
const COUNTS = Object.fromEntries(PAYMENT_STATUSES.map((status) => [status, 0]));

describe('operations pages', () => {
  const monitoring = {
    overview: vi.fn(),
    payments: vi.fn(),
    payment: vi.fn(),
    openReviews: vi.fn(),
    closeReview: vi.fn(),
    providers: vi.fn(),
  };
  const audit = { entries: vi.fn() };
  const open = (url: string) =>
    openPage(OPERATIONS_ROUTES, url, [
      { provide: MonitoringGateway, useValue: monitoring },
      { provide: AuditGateway, useValue: audit },
    ]);
  const url = () => TestBed.inject(Router).url;

  beforeEach(() => {
    monitoring.overview.mockReset().mockReturnValue(
      of({
        activeMerchants: 6,
        suspendedMerchants: 1,
        openReviews: 2,
        deadWebhooks: 3,
        counts: { ...COUNTS, SUCCEEDED: 9, FAILED: 1, PROCESSING: 4 },
      }),
    );
    monitoring.payments.mockReset().mockReturnValue(of({ items: [PAYMENT], nextCursor: null }));
    monitoring.payment.mockReset().mockReturnValue(of({ ...PAYMENT, reviews: [REVIEW] }));
    monitoring.openReviews.mockReset().mockReturnValue(of({ items: [REVIEW], nextCursor: null }));
    monitoring.closeReview.mockReset().mockReturnValue(of(undefined));
    monitoring.providers.mockReset();
    audit.entries.mockReset();
  });

  describe('dashboard', () => {
    it('shows the figures, the reviews and the latest payments', async () => {
      const { text, link } = await open('/dashboard');
      expect(text()).toContain('Taxa de sucesso 90%');
      expect(text()).toContain('Pagamentos em curso 4');
      expect(text()).toContain('1 suspenso');
      expect(text()).toContain('Contradiz o estado final');
      expect(link('FT-1042')?.getAttribute('href')).toBe('/transactions/p1');
    });

    it('keeps the other parts when the figures fail', async () => {
      monitoring.overview.mockReturnValue(throwError(() => new ApiError('unavailable')));
      const { text } = await open('/dashboard');
      expect(text()).toContain('temporariamente indisponível');
      expect(text()).toContain('Loja A');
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
      const { page, click } = await open('/transactions?merchant=m1&status=NOPE&cursor=c1');
      expect(monitoring.payments).toHaveBeenLastCalledWith({
        merchant: 'm1',
        limit: 20,
        cursor: 'c1',
      });
      const search = page.querySelector<HTMLInputElement>('input[type=search]');
      if (search) {
        search.value = ' FT-1 ';
        search.dispatchEvent(new Event('input'));
      }
      await click('Pesquisar');
      expect(url()).toBe('/transactions?reference=FT-1&merchant=m1');
    });

    it('explains an empty result', async () => {
      monitoring.payments.mockReturnValue(of(NONE));
      const { text, link } = await open('/transactions?reference=X');
      expect(text()).toContain('Nenhum pagamento com estes filtros');
      expect(link('Limpar filtros')?.getAttribute('href')).toBe('/transactions');
    });
  });

  describe('payment', () => {
    it('closes a review with an explanation, then reads the payment again', async () => {
      const { type, click, text } = await open('/transactions/p1');
      await click('Fechar revisão');
      expect(text()).toContain('Escreva entre 1 e 1000 caracteres');
      expect(monitoring.closeReview).not.toHaveBeenCalled();

      monitoring.payment.mockReturnValue(
        of({
          ...PAYMENT,
          reviews: [{ ...REVIEW, closedAt: '2026-03-18T12:00:00Z', resolution: 'Reembolsado' }],
        }),
      );
      await type('Conclusão', ' Reembolsado ');
      await click('Fechar revisão');
      expect(monitoring.closeReview).toHaveBeenCalledWith('r1', 'Reembolsado');
      expect(text()).toContain('Fechada em');
    });

    it('cannot close a review while the outcome is unknown', async () => {
      monitoring.payment.mockReturnValue(
        of({ ...PAYMENT, status: 'PROCESSING', reviews: [REVIEW] }),
      );
      const { button, text } = await open('/transactions/p1');
      expect(button('Fechar revisão')).toBeUndefined();
      expect(text()).toContain('O cliente pode já ter pago');
      expect(text()).toContain('quando o pagamento tiver um estado final');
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
    const route = {
      method: 'MPESA',
      provider: 'MOCK',
      statusQuery: true,
      succeeded: 5,
      failed: 1,
      open: 0,
    };

    it('says that no real provider is connected', async () => {
      monitoring.providers.mockReturnValue(
        of([route, { ...route, method: 'VISA', provider: null }]),
      );
      const { text } = await open('/providers');
      expect(text()).toContain('Nenhum operador real está ligado');
      expect(text()).toContain('Simulado');
      expect(text()).toContain('Sem operador');
    });

    it('drops that notice when one is, or when nobody knows', async () => {
      monitoring.providers.mockReturnValue(of([{ ...route, provider: 'REAL' }]));
      const { text } = await open('/providers');
      expect(text()).toContain('REAL');
      expect(text()).not.toContain('Nenhum operador real');
    });
  });

  it('lists the actions of one merchant in the audit log', async () => {
    audit.entries.mockReturnValue(
      of({
        items: [
          {
            id: 'a1',
            occurredAt: '2026-03-18T09:30:00Z',
            merchant: { id: 'm1', name: 'Loja A' },
            actor: 'ana',
            origin: 'pc',
            action: 'merchant.suspended',
            resourceType: 'merchant',
            resourceId: 'm1',
          },
        ],
        nextCursor: null,
      }),
    );
    const { text, page } = await open('/audit-logs?merchant=m1');
    expect(audit.entries).toHaveBeenCalledWith({ merchant: 'm1', limit: 20, cursor: undefined });
    expect(text()).toContain('Só um comerciante: Loja A');
    expect(text()).toContain('Comerciante suspenso');
    expect(page.querySelectorAll('td button')).toHaveLength(0);
  });

  it('opens the next page of reviews', async () => {
    monitoring.openReviews.mockReturnValue(of({ items: [REVIEW], nextCursor: 'r1' }));
    const { click } = await open('/reviews');
    await click('Página seguinte');
    expect(url()).toBe('/reviews?cursor=r1');
  });
});
