import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { firstValueFrom } from 'rxjs';
import { APP_CONFIG, provideApiClient } from '@alvorpay/shared/services';
import { AuthenticationGateway } from './authentication-gateway';
import { provideHttpAuthentication } from './http-authentication';

const USER = { id: 'u', name: 'Ana', email: 'ana@exemplo.co.mz', isEmailVerified: true };

describe('HttpAuthentication', () => {
  let http: HttpTestingController;
  let gateway: AuthenticationGateway;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideApiClient(),
        provideHttpClientTesting(),
        provideHttpAuthentication(),
        {
          provide: APP_CONFIG,
          useValue: { environment: 'testing', apiBaseUrl: '/api/v1', demonstration: false },
        },
      ],
    });
    http = TestBed.inject(HttpTestingController);
    gateway = TestBed.inject(AuthenticationGateway);
  });

  afterEach(() => http.verify());

  function answerSession(): void {
    http.expectOne('/api/v1/auth/session').flush({
      user: USER,
      staffRole: 'SUPPORT',
      permissions: ['platform:dashboard:read'],
      memberships: [{ merchantId: 'm', role: 'VIEWER', permissions: ['payments:read'] }],
    });
    http
      .expectOne('/api/v1/portal/merchants')
      .flush([{ id: 'm', name: 'Loja', status: 'ACTIVE', role: 'VIEWER' }]);
  }

  it('joins the merchants with what the person may do there', async () => {
    const restored = firstValueFrom(gateway.restore());
    answerSession();
    expect(await restored).toEqual({
      user: USER,
      staff: { role: 'SUPPORT', permissions: ['platform:dashboard:read'] },
      merchants: [
        { id: 'm', name: 'Loja', status: 'ACTIVE', role: 'VIEWER', permissions: ['payments:read'] },
      ],
    });
  });

  it('has no session after a 401, and fails when the server gives no answer', async () => {
    const nobody = firstValueFrom(gateway.restore());
    http
      .expectOne('/api/v1/auth/session')
      .flush({ code: 'UNAUTHENTICATED' }, { status: 401, statusText: 'Unauthorized' });
    expect(await nobody).toBeNull();
    http.match(() => true);

    const failed = firstValueFrom(gateway.restore());
    http.expectOne('/api/v1/auth/session').error(new ProgressEvent('error'));
    await expect(failed).rejects.toMatchObject({ kind: 'offline' });
    http.match(() => true);
  });

  it('reads no session while a second factor is missing', async () => {
    const step = firstValueFrom(gateway.signIn({ email: USER.email, password: 'x' }));
    http
      .expectOne({ method: 'POST', url: '/api/v1/auth/sign-in' })
      .flush({ nextStep: 'ENTER_CODE', user: USER, recoveryCodes: [] });
    expect(await step).toBe('ENTER_CODE');
  });

  it('answers with the session and recovery codes after the second factor', async () => {
    const confirmed = firstValueFrom(gateway.confirmSecondFactor('123456'));
    http
      .expectOne({ method: 'POST', url: '/api/v1/auth/second-factor' })
      .flush({ nextStep: 'COMPLETE', user: USER, recoveryCodes: ['r1'] });
    answerSession();
    expect(await confirmed).toMatchObject({ recoveryCodes: ['r1'], session: { user: USER } });
  });
});
