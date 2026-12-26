import { Provider } from '@angular/core';
import { ApiKeysGateway } from '../api-keys/api-keys-gateway';
import { RequestLogsGateway } from '../request-logs-gateway';
import { SandboxGateway } from '../sandbox-gateway';
import { UnavailableRequestLogs } from '../unavailable-request-logs';
import { HttpApiKeys } from './http-api-keys';
import { HttpSandbox } from './http-sandbox';

export function provideHttpDeveloperTools(): Provider[] {
  return [
    { provide: ApiKeysGateway, useClass: HttpApiKeys },
    { provide: SandboxGateway, useClass: HttpSandbox },
    // The backend keeps no log of API requests. See docs/frontend/backend-dependencies.md.
    { provide: RequestLogsGateway, useClass: UnavailableRequestLogs },
  ];
}
