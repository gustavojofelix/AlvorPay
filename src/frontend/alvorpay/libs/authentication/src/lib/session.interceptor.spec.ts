import { HttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { ApiError } from '@alvorpay/shared/models';
import { APP_CONFIG, provideApiClient } from '@alvorpay/shared/services';
import { provideDemoAuthentication } from './demo/provide-demo-authentication';
import { sessionInterceptor } from './session.interceptor';
import { SessionStore } from './session-store';

describe('sessionInterceptor', () => {
  let http: HttpClient;
  let server: HttpTestingController;
  let session: SessionStore;

  beforeEach(async () => {
    sessionStorage.clear();
    TestBed.configureTestingModule({
      providers: [
        provideRouter([]),
        provideApiClient(sessionInterceptor),
        provideHttpClientTesting(),
        provideDemoAuthentication({ delay: 0 }),
        {
          provide: APP_CONFIG,
          useValue: { environment: 'testing', apiBaseUrl: '/api/v1', demonstration: true },
        },
      ],
    });
    http = TestBed.inject(HttpClient);
    server = TestBed.inject(HttpTestingController);
    session = TestBed.inject(SessionStore);
    await session.signIn({ email: 'a@b.mz', password: 'x' });
  });

  it('sends the session to the API only', () => {
    for (const url of ['/api/v1/payments', '/api/v10/other', 'https://example.com/api/v1/x']) {
      http.get(url).subscribe();
    }
    expect(server.expectOne('/api/v1/payments').request.withCredentials).toBe(true);
    expect(server.expectOne('/api/v10/other').request.withCredentials).toBe(false);
    expect(server.expectOne('https://example.com/api/v1/x').request.withCredentials).toBe(false);
  });

  it.each([
    [401, 'unauthorized', false],
    [403, 'forbidden', true],
  ])('after %i reports "%s", and signed in is %s', (status, kind, signedIn) => {
    const navigate = vi.spyOn(TestBed.inject(Router), 'navigate').mockResolvedValue(true);
    let caught: ApiError | undefined;
    http.get('/api/v1/payments').subscribe({ error: (error: ApiError) => (caught = error) });
    server.expectOne('/api/v1/payments').flush({}, { status, statusText: 'Error' });
    expect(caught?.kind).toBe(kind);
    expect(session.signedIn()).toBe(signedIn);
    expect(navigate).toHaveBeenCalledTimes(signedIn ? 0 : 1);
  });
});
