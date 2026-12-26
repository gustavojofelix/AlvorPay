import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { Observable, Subject, of, throwError } from 'rxjs';
import { AuthenticationGateway, SessionStore } from '@alvorpay/authentication';
import { merchantAccount } from '@alvorpay/authentication/testing';
import {
  Payment,
  PaymentReportsGateway,
  PaymentSummary,
  PaymentsGateway,
} from '@alvorpay/payments';
import { ApiError, DateRange } from '@alvorpay/shared/models';
import { Clock } from '@alvorpay/shared/services';
import { DashboardPage } from './dashboard';

const mzn = (amount: number) => ({ amount, currency: 'MZN' });

function summary(merchantId: string, range: DateRange, succeeded = 90): PaymentSummary {
  return {
    merchantId,
    range,
    collected: mzn(succeeded * 100_000),
    previouslyCollected: mzn(8_000_000),
    refunded: mzn(0),
    counts: {
      CREATED: 0,
      PENDING: succeeded && 2,
      PROCESSING: succeeded && 3,
      SUCCEEDED: succeeded,
      FAILED: succeeded && 8,
      EXPIRED: succeeded && 2,
      CANCELLED: 0,
    },
    daily: [
      { day: '2026-03-17', collected: mzn(succeeded * 40_000), succeeded: 40 },
      { day: '2026-03-18', collected: mzn(succeeded * 60_000), succeeded: 50 },
    ],
    methods: [
      { method: 'EMOLA', collected: mzn(succeeded * 30_000), succeeded: 30 },
      { method: 'MPESA', collected: mzn(succeeded * 70_000), succeeded: 60 },
    ],
  };
}

const PAYMENT: Payment = {
  id: '1',
  merchantReference: 'FT-1042',
  amount: mzn(125_050),
  method: 'MPESA',
  status: 'PROCESSING',
  failureReason: null,
  providerReference: null,
  customerPhoneNumber: '*********567',
  createdAt: '2026-03-18T09:30:00Z',
  updatedAt: '2026-03-18T09:30:00Z',
};

describe('DashboardPage', () => {
  const reports = {
    summarise: vi.fn<(id: string, range: DateRange) => Observable<PaymentSummary>>(),
  };
  const payments = { list: vi.fn() };
  let fixture: ComponentFixture<DashboardPage>;
  let page: HTMLElement;

  beforeEach(async () => {
    localStorage.clear();
    vi.stubGlobal(
      'ResizeObserver',
      class {
        observe = vi.fn();
        disconnect = vi.fn();
      },
    );
    HTMLDialogElement.prototype.showModal = vi.fn();
    reports.summarise.mockReset().mockImplementation((id, range) => of(summary(id, range)));
    payments.list.mockReset().mockReturnValue(of({ items: [PAYMENT], nextCursor: null }));
    TestBed.configureTestingModule({
      providers: [
        provideRouter([]),
        { provide: PaymentReportsGateway, useValue: reports },
        { provide: PaymentsGateway, useValue: payments },
        {
          provide: AuthenticationGateway,
          useValue: {
            signIn: () =>
              of({
                user: { id: 'u', name: 'Ana', email: 'a@b.mz', isEmailVerified: true },
                staff: null,
                merchants: [
                  merchantAccount({ id: 'a', name: 'A' }),
                  merchantAccount({ id: 'b', name: 'B' }),
                ],
              }),
          },
        },
      ],
    });
    vi.spyOn(TestBed.inject(Clock), 'now').mockReturnValue(new Date('2026-03-18T12:00:00Z'));
    await TestBed.inject(SessionStore).signIn({ email: '', password: '' });
  });

  async function render(): Promise<void> {
    fixture = TestBed.createComponent(DashboardPage);
    page = fixture.nativeElement;
    await fixture.whenStable();
  }

  const text = () => page.textContent?.replace(/\s+/g, ' ') ?? '';

  it('shows the figures of the last 30 days', async () => {
    await render();
    expect(reports.summarise).toHaveBeenCalledWith('a', { from: '2026-02-17', to: '2026-03-18' });
    expect(text()).toContain('90 000,00 MZN');
    expect(text()).toContain('+12,5% face aos 30 dias anteriores');
    expect(text()).toContain('Taxa de sucesso 90%');
    expect(text()).toContain('Em curso 5');
  });

  it('lists recent payments with their status in words', async () => {
    await render();
    expect(text()).toContain('FT-1042');
    expect(text()).toContain('Em processamento');
    expect(text()).toContain('1 250,50 MZN');
  });

  it('puts the largest payment method first', async () => {
    await render();
    const names = Array.from(page.querySelectorAll('rp-method-breakdown li .labels')).map(
      (labels) => labels.firstElementChild?.textContent,
    );
    expect(names).toEqual(['M-Pesa', 'e-Mola']);
  });

  it('keeps the figures while another period loads', async () => {
    await render();
    reports.summarise.mockReturnValue(new Subject());
    const select = page.querySelector('select') as HTMLSelectElement;
    select.value = '7';
    select.dispatchEvent(new Event('change'));
    fixture.detectChanges();
    expect(reports.summarise).toHaveBeenLastCalledWith('a', {
      from: '2026-03-12',
      to: '2026-03-18',
    });
    expect(text()).toContain('90 000,00 MZN');
    expect(page.querySelector('ds-dashboard-layout')?.getAttribute('aria-busy')).toBe('true');
  });

  it('never shows the figures of one merchant under another', async () => {
    await render();
    reports.summarise.mockReturnValue(new Subject());
    payments.list.mockReturnValue(new Subject());
    TestBed.inject(SessionStore).chooseMerchant('b');
    fixture.detectChanges();
    expect(reports.summarise).toHaveBeenLastCalledWith('b', expect.anything());
    expect(text()).not.toContain('90 000,00 MZN');
    expect(text()).not.toContain('FT-1042');
  });

  it('shows the recent payments even if the totals fail, and can try again', async () => {
    reports.summarise.mockReturnValue(throwError(() => new ApiError('unavailable')));
    await render();
    expect(page.querySelector('[role=alert]')?.textContent).toContain('temporariamente');
    expect(text()).toContain('FT-1042');

    reports.summarise.mockImplementation((id, range) => of(summary(id, range)));
    page.querySelector<HTMLElement>('[role=alert] button')?.click();
    await fixture.whenStable();
    expect(text()).toContain('90 000,00 MZN');
  });

  it('explains an empty period', async () => {
    reports.summarise.mockImplementation((id, range) => of(summary(id, range, 0)));
    await render();
    expect(text()).toContain('Sem pagamentos neste período');
  });

  it('offers the chart as a table, and reads each day to the keyboard', async () => {
    await render();
    const chart = page.querySelector('[role=slider]') as HTMLElement;
    chart.dispatchEvent(new KeyboardEvent('keydown', { key: 'Home' }));
    await fixture.whenStable();
    expect(chart.getAttribute('aria-valuetext')).toMatch(/17 de março.*36\s000,00/);

    const button = Array.from(page.querySelectorAll('button')).find(
      (candidate) => candidate.textContent?.trim() === 'Tabela',
    );
    button?.click();
    await fixture.whenStable();
    expect(page.querySelectorAll('rp-volume-card tbody tr')).toHaveLength(2);
  });
});
