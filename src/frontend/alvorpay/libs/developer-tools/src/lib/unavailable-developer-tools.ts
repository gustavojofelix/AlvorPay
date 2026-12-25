import { Injectable, Provider } from '@angular/core';
import { Observable, throwError } from 'rxjs';
import { ApiError } from '@alvorpay/shared/models';
import { ApiKeysGateway } from './api-keys/api-keys-gateway';
import { RequestLogsGateway } from './request-logs-gateway';
import { SandboxGateway } from './sandbox-gateway';

const notIntegrated = (): Observable<never> => throwError(() => new ApiError('not-integrated'));

@Injectable()
class UnavailableApiKeys implements ApiKeysGateway {
  readonly list = notIntegrated;
  readonly create = notIntegrated;
  readonly revoke = notIntegrated;
}

@Injectable()
class UnavailableSandbox implements SandboxGateway {
  readonly createPayment = notIntegrated;
  readonly readPayment = notIntegrated;
  readonly payments = notIntegrated;
}

@Injectable()
class UnavailableRequestLogs implements RequestLogsGateway {
  readonly list = notIntegrated;
  readonly get = notIntegrated;
}

/** For production until the backend exists. */
export function provideUnavailableDeveloperTools(): Provider[] {
  return [
    { provide: ApiKeysGateway, useClass: UnavailableApiKeys },
    { provide: SandboxGateway, useClass: UnavailableSandbox },
    { provide: RequestLogsGateway, useClass: UnavailableRequestLogs },
  ];
}
