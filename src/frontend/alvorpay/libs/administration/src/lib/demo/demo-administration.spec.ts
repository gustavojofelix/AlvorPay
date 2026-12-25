import { TestBed } from '@angular/core/testing';
import { firstValueFrom } from 'rxjs';
import { OPEN_STATUSES, PAYMENT_STATUSES, countPayments } from '@alvorpay/payments';
import { Clock } from '@alvorpay/shared/services';
import { DemoAdministration } from './demo-administration';
import { provideDemoAdministration } from './provide-demo-administration';

class NoonClock extends Clock {
  override now(): Date {
    return new Date('2026-03-18T10:00:00Z');
  }
}

describe('DemoAdministration', () => {
  let demo: DemoAdministration;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideDemoAdministration({ delay: 0 }), { provide: Clock, useClass: NoonClock }],
    });
    demo = TestBed.inject(DemoAdministration);
  });

  const audit = async (merchant?: string) =>
    (await firstValueFrom(demo.entries({ merchant, limit: 100 }))).items;
  const reviews = async () => (await firstValueFrom(demo.openReviews({ limit: 100 }))).items;

  it('registers an active merchant without payment methods, and records it', async () => {
    const id = await firstValueFrom(demo.register('  Nova  '));
    const merchant = await firstValueFrom(demo.merchant(id));
    expect(merchant).toMatchObject({ name: 'Nova', status: 'ACTIVE', paymentMethods: [] });
    const [latest] = await audit();
    expect(latest).toMatchObject({ action: 'merchant.registered', resourceId: id });
    await expect(firstValueFrom(demo.register(' '))).rejects.toMatchObject({ kind: 'invalid' });
  });

  it('records a change once, even when it is repeated', async () => {
    const before = (await audit()).length;
    await firstValueFrom(demo.changeStatus('demo-merchant-1', 'SUSPENDED'));
    await firstValueFrom(demo.changeStatus('demo-merchant-1', 'SUSPENDED'));
    await firstValueFrom(demo.changePaymentMethod('demo-merchant-1', 'VISA', true));
    await firstValueFrom(demo.changePaymentMethod('demo-merchant-1', 'VISA', true));
    expect((await audit()).slice(0, -before).map(({ action }) => action)).toEqual([
      'merchant.payment-method-enabled:VISA',
      'merchant.suspended',
    ]);
  });

  it('refuses a new application for a suspended merchant', async () => {
    await expect(
      firstValueFrom(demo.registerApplication('demo-merchant-5', 'Outra')),
    ).rejects.toMatchObject({ code: 'MERCHANT_SUSPENDED' });
  });

  it('pages through every merchant once, newest first', async () => {
    const names: string[] = [];
    let cursor: string | undefined;
    do {
      const page = await firstValueFrom(demo.merchants({ limit: 3, cursor }));
      names.push(...page.items.map(({ name }) => name));
      cursor = page.nextCursor ?? undefined;
    } while (cursor);
    expect(names).toHaveLength(7);
    expect(new Set(names).size).toBe(7);
    expect(names[0]).toBe('Ginásio Exemplo');
  });

  it('finds merchants by part of a name and by status', async () => {
    const found = await firstValueFrom(demo.merchants({ limit: 9, name: 'FARM' }));
    expect(found.items.map(({ name }) => name)).toEqual(['Farmácia Exemplo']);
    const suspended = await firstValueFrom(demo.merchants({ limit: 9, status: 'SUSPENDED' }));
    expect(suspended.items.map(({ name }) => name)).toEqual(['Eventos Exemplo']);
  });

  it('pages through payments of every merchant, newest first', async () => {
    const first = await firstValueFrom(demo.payments({ limit: 30 }));
    const second = await firstValueFrom(
      demo.payments({ limit: 30, cursor: first.nextCursor ?? undefined }),
    );
    const all = [...first.items, ...second.items];
    expect(new Set(all.map(({ id }) => id)).size).toBe(60);
    expect(all.map(({ id }) => id)).toEqual(
      all
        .map(({ id }) => id)
        .sort()
        .reverse(),
    );
    expect(new Set(all.map(({ merchantId }) => merchantId)).size).toBeGreaterThan(1);
  });

  it('filters payments by merchant and status', async () => {
    const { items } = await firstValueFrom(
      demo.payments({ limit: 10, merchant: 'demo-merchant-3', status: 'FAILED' }),
    );
    expect(items).toHaveLength(10);
    expect(
      items.every((item) => item.merchantId === 'demo-merchant-3' && item.status === 'FAILED'),
    ).toBe(true);
  });

  it('gives figures that agree with each other', async () => {
    const overview = await firstValueFrom(demo.overview());
    const providers = await firstValueFrom(demo.providers());
    const sum = (key: 'succeeded' | 'open' | 'failed') =>
      providers.reduce((total, provider) => total + provider[key], 0);
    expect(sum('succeeded')).toBe(overview.counts.SUCCEEDED);
    expect(sum('open')).toBe(countPayments(overview, OPEN_STATUSES));
    expect(sum('succeeded') + sum('open') + sum('failed')).toBe(
      countPayments(overview, PAYMENT_STATUSES),
    );
    expect(overview.openReviews).toBe((await reviews()).length);
    expect(providers.filter(({ provider }) => provider === null).map((p) => p.method)).toEqual([
      'VISA',
      'MASTERCARD',
    ]);
  });

  it('closes a review only when its payment has a final status', async () => {
    const open = await reviews();
    const blocked = open.find(({ payment }) => OPEN_STATUSES.includes(payment.status));
    const ready = open.find(({ payment }) => !OPEN_STATUSES.includes(payment.status));
    if (!blocked || !ready) {
      throw new Error('The examples must have both kinds of review.');
    }
    await expect(firstValueFrom(demo.closeReview(blocked.id, 'x'))).rejects.toMatchObject({
      code: 'PAYMENT_NOT_FINISHED',
    });
    await expect(firstValueFrom(demo.closeReview(ready.id, ' '))).rejects.toMatchObject({
      code: 'INVALID_RESOLUTION',
    });
    await firstValueFrom(demo.closeReview(ready.id, ' Reembolsado '));
    expect((await reviews()).map(({ id }) => id)).not.toContain(ready.id);
    const payment = await firstValueFrom(demo.payment(ready.payment.id));
    expect(payment.reviews).toEqual([expect.objectContaining({ resolution: 'Reembolsado' })]);
    expect((await audit())[0].action).toBe('payment-review.closed');
    await expect(firstValueFrom(demo.closeReview(ready.id, 'x'))).rejects.toMatchObject({
      kind: 'not-found',
    });
  });

  it('lists reviews from the longest wait', async () => {
    const opened = (await reviews()).map(({ openedAt }) => openedAt);
    expect(opened).toEqual([...opened].sort());
  });
});
