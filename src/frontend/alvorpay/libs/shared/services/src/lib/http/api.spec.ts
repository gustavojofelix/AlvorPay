import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { ApiError } from '@alvorpay/shared/models';
import { APP_CONFIG } from '../app-config.token';
import { Api } from './api';
import { provideApiClient } from './provide-api-client';

describe('Api', () => {
  let api: Api;
  let server: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideApiClient(),
        provideHttpClientTesting(),
        {
          provide: APP_CONFIG,
          useValue: { environment: 'testing', apiBaseUrl: '/api/v1', demonstration: false },
        },
      ],
    });
    api = TestBed.inject(Api);
    server = TestBed.inject(HttpTestingController);
  });

  afterEach(() => vi.useRealTimers());

  it('leaves out the filters that are not set', () => {
    api.get('/payments', { status: '', cursor: undefined, limit: 20, openOnly: false }).subscribe();
    server.expectOne('/api/v1/payments?limit=20&openOnly=false');
  });

  it('sends an idempotency key only when there is one', () => {
    api.post('/refunds', { amount: 1 }, 'key-1').subscribe();
    api.post('/other').subscribe();
    const refund = server.expectOne('/api/v1/refunds').request;
    expect(refund.headers.get('Idempotency-Key')).toBe('key-1');
    expect(server.expectOne('/api/v1/other').request.headers.has('Idempotency-Key')).toBe(false);
  });

  it('gives up on a server that does not answer, without sending the request again', () => {
    vi.useFakeTimers();
    let caught: ApiError | undefined;
    api.post('/payments').subscribe({ error: (error: ApiError) => (caught = error) });
    const request = server.expectOne('/api/v1/payments');
    vi.advanceTimersByTime(30_000);
    expect(caught?.kind).toBe('unavailable');
    expect(request.cancelled).toBe(true);
    server.verify();
  });
});
