import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { firstValueFrom } from 'rxjs';
import { APP_CONFIG, provideApiClient } from '@alvorpay/shared/services';
import { CheckoutGateway } from './checkout-gateway';
import { provideHttpCheckout } from './http-checkout';

describe('HttpCheckout', () => {
  beforeEach(() =>
    TestBed.configureTestingModule({
      providers: [
        provideApiClient(),
        provideHttpClientTesting(),
        provideHttpCheckout(),
        {
          provide: APP_CONFIG,
          useValue: { environment: 'testing', apiBaseUrl: '/api/v1', demonstration: false },
        },
      ],
    }),
  );

  const session = {
    id: 's',
    merchantName: 'Loja',
    merchantReference: 'FT-1',
    description: null,
    amount: { amount: 15_000, currency: 'MZN' },
    methods: ['MPESA'],
    acceptsPayment: true,
    returnUrl: null,
    cancelUrl: null,
    expiresAt: '2026-03-18T10:00:00Z',
    payment: null,
  };

  it('sends the method and phone number only, never an amount or a merchant', async () => {
    const http = TestBed.inject(HttpTestingController);
    const paid = firstValueFrom(
      TestBed.inject(CheckoutGateway).pay(
        's',
        { method: 'MPESA', customerPhoneNumber: '258841234567' },
        'key-1',
      ),
    );
    const { request, flush } = (() => {
      const sent = http.expectOne('/api/v1/checkout/sessions/s/payments');
      return { request: sent.request, flush: (body: object) => sent.flush(body) };
    })();
    expect(request.body).toEqual({ method: 'MPESA', customerPhoneNumber: '258841234567' });
    expect(request.headers.get('Idempotency-Key')).toBe('key-1');
    flush(session);
    expect((await paid).methods).toEqual(['MPESA']);
  });

  it('refuses a status that it does not know, instead of guessing', async () => {
    const http = TestBed.inject(HttpTestingController);
    const read = firstValueFrom(TestBed.inject(CheckoutGateway).session('s'));
    http.expectOne('/api/v1/checkout/sessions/s').flush({
      ...session,
      payment: { id: 'p', method: 'MPESA', status: 'NEW', failureReason: null, updatedAt: '' },
    });
    await expect(read).rejects.toThrow();
  });
});
