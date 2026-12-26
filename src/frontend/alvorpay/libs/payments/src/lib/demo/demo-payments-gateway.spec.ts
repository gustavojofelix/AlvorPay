import { TestBed } from '@angular/core/testing';
import { firstValueFrom } from 'rxjs';
import { Clock } from '@alvorpay/shared/services';
import { countPayments } from '../payment-summary';
import { PaymentReportsGateway } from '../payment-reports-gateway';
import { PaymentsGateway } from '../payments-gateway';
import { provideDemoPayments } from './provide-demo-payments';

const NOW = new Date('2026-03-18T12:00:00Z');

describe('demo payments', () => {
  beforeEach(() => {
    TestBed.configureTestingModule({ providers: [provideDemoPayments({ delay: 0 })] });
    vi.spyOn(TestBed.inject(Clock), 'now').mockReturnValue(NOW);
  });

  const list = (query: { limit: number; cursor?: string; merchantId?: string }) =>
    firstValueFrom(TestBed.inject(PaymentsGateway).list({ merchantId: 'a', ...query }));

  it('gives totals that agree with each other', async () => {
    const summary = await firstValueFrom(
      TestBed.inject(PaymentReportsGateway).summarise('a', {
        from: '2026-03-01',
        to: '2026-03-18',
      }),
    );
    const sum = (parts: readonly { collected: { amount: number }; succeeded: number }[]) => [
      parts.reduce((total, part) => total + part.collected.amount, 0),
      parts.reduce((total, part) => total + part.succeeded, 0),
    ];
    expect(summary.daily).toHaveLength(18);
    expect(countPayments(summary)).toBeGreaterThan(300);
    expect(sum(summary.daily)).toEqual([summary.collected.amount, summary.counts.SUCCEEDED]);
    expect(sum(summary.methods)).toEqual([summary.collected.amount, summary.counts.SUCCEEDED]);
  });

  it('follows cursors without gaps or repeats, newest first', async () => {
    const whole = await list({ limit: 60 });
    const first = await list({ limit: 30 });
    const second = await list({ limit: 30, cursor: first.nextCursor ?? undefined });
    const ids = [...first.items, ...second.items].map((payment) => payment.id);
    expect(ids).toEqual(whole.items.map((payment) => payment.id));
    expect(ids).toEqual([...ids].sort().reverse());
  });

  it('finds a payment again, but only for its own merchant', async () => {
    const { items } = await list({ limit: 60 });
    const gateway = TestBed.inject(PaymentsGateway);
    const last = items[59];
    expect(await firstValueFrom(gateway.get('a', last.id))).toMatchObject(last);
    for (const [merchantId, id] of [
      ['b', last.id],
      ['a', 'nonsense'],
    ]) {
      await expect(firstValueFrom(gateway.get(merchantId, id))).rejects.toMatchObject({
        kind: 'not-found',
      });
    }
  });

  it('never shows the future, or a phone number', async () => {
    const { items } = await list({ limit: 100 });
    expect(items.every((payment) => Date.parse(payment.createdAt) <= NOW.getTime())).toBe(true);
    expect(items.every((payment) => /^\*{9}\d{3}$/.test(payment.customerPhoneNumber))).toBe(true);
  });

  it('separates merchants', async () => {
    const [a, b] = [await list({ limit: 5 }), await list({ limit: 5, merchantId: 'b' })];
    expect(a.items[0].id).not.toBe(b.items[0].id);
  });
});
