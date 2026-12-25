import { HttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { ApiError } from '@alvorpay/shared/models';
import { provideApiClient } from './provide-api-client';

describe('provideApiClient', () => {
  function failWith(status: number, body: object): ApiError {
    TestBed.configureTestingModule({ providers: [provideApiClient(), provideHttpClientTesting()] });
    let caught: unknown;
    TestBed.inject(HttpClient)
      .get('/test')
      .subscribe({ error: (error: unknown) => (caught = error) });
    TestBed.inject(HttpTestingController)
      .expectOne('/test')
      .flush(body, { status, statusText: 'Error' });
    expect(caught).toBeInstanceOf(ApiError);
    return caught as ApiError;
  }

  it('keeps the code and trace ID of a problem', () => {
    const error = failWith(403, { code: 'MERCHANT_SUSPENDED', traceId: 'abc' });
    expect([error.kind, error.code, error.traceId]).toEqual([
      'forbidden',
      'MERCHANT_SUSPENDED',
      'abc',
    ]);
  });

  it('reports server faults as unavailable', () => {
    expect(failWith(503, {}).kind).toBe('unavailable');
  });
});
