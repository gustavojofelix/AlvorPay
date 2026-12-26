import { of } from 'rxjs';
import { openPage } from '@alvorpay/applications/testing';
import { PaymentReportsGateway } from '@alvorpay/payments';
import { provideDemoPayments } from '@alvorpay/payments/demo';
import { Clock } from '@alvorpay/shared/services';
import { ReportsPage } from './reports';

describe('ReportsPage', () => {
  it('asks the server for the totals of one application', async () => {
    vi.stubGlobal(
      'ResizeObserver',
      class {
        observe = vi.fn();
        disconnect = vi.fn();
      },
    );
    const summarise = vi.fn(() =>
      of({
        merchantId: 'a',
        range: { from: '2026-02-17', to: '2026-03-18' },
        collected: { amount: 125_050, currency: 'MZN' },
        previouslyCollected: { amount: 0, currency: 'MZN' },
        refunded: { amount: 5_000, currency: 'MZN' },
        counts: {
          CREATED: 0,
          PENDING: 0,
          PROCESSING: 0,
          SUCCEEDED: 3,
          FAILED: 1,
          EXPIRED: 0,
          CANCELLED: 0,
        },
        daily: [],
        methods: [],
      }),
    );
    const view = await openPage([{ path: 'reports', component: ReportsPage }], '/reports', [
      provideDemoPayments({ delay: 0 }),
      { provide: PaymentReportsGateway, useValue: { summarise } },
      {
        provide: Clock,
        useValue: { now: () => new Date('2026-03-18T10:00:00Z'), today: () => '2026-03-18' },
      },
    ]);
    const range = { from: '2026-02-17', to: '2026-03-18' };
    expect(summarise).toHaveBeenCalledWith('a', range, undefined);
    expect(view.text()).toContain('1 250,50 MZN');
    expect(view.text()).toContain('50,00 MZN');
    const select = view.page.querySelector('ds-select select') as HTMLSelectElement;
    select.value = 'a2';
    select.dispatchEvent(new Event('change'));
    await view.settle();
    expect(summarise).toHaveBeenLastCalledWith('a', range, 'a2');
  });
});
