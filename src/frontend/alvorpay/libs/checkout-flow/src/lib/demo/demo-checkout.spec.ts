import { TestBed } from '@angular/core/testing';
import { firstValueFrom } from 'rxjs';
import { CheckoutGateway } from '../checkout-gateway';
import { provideDemoCheckout } from './provide-demo-checkout';

describe('DemoCheckout', () => {
  let gateway: CheckoutGateway;
  const pay = (ending: string, key = 'k') =>
    firstValueFrom(
      gateway.pay('demo', { method: 'MPESA', customerPhoneNumber: `258841234${ending}` }, key),
    );
  const read = () => firstValueFrom(gateway.session('demo'));

  beforeEach(() => {
    TestBed.configureTestingModule({ providers: provideDemoCheckout({ delay: 0 }) });
    gateway = TestBed.inject(CheckoutGateway);
  });

  it.each([
    ['567', 'SUCCEEDED', false],
    ['001', 'FAILED', true],
    ['005', 'PROCESSING', false],
    ['007', 'EXPIRED', true],
  ])('a number that ends in %s gives %s', async (ending, status, acceptsPayment) => {
    expect((await pay(ending)).payment?.status).toBe('PENDING');
    expect((await read()).payment?.status).toBe('PROCESSING');
    expect(await read()).toMatchObject({ acceptsPayment, payment: { status } });
  });

  it('starts one payment for each key, and one at a time', async () => {
    const first = await pay('567');
    expect((await pay('567')).payment?.id).toBe(first.payment?.id);
    await expect(pay('567', 'other')).rejects.toMatchObject({ kind: 'conflict' });
  });

  it('can lose the answer of a payment that has started', async () => {
    await expect(pay('003')).rejects.toMatchObject({ kind: 'offline' });
    expect((await read()).payment?.status).toBe('PROCESSING');
  });

  it('does not know other sessions', async () => {
    await expect(firstValueFrom(gateway.session('x'))).rejects.toMatchObject({
      kind: 'not-found',
    });
  });
});
