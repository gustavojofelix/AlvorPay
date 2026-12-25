import { Provider } from '@angular/core';
import { ApiKeysGateway } from '../api-keys/api-keys-gateway';
import { RequestLogsGateway } from '../request-logs-gateway';
import { SandboxGateway } from '../sandbox-gateway';
import { DemoApi } from './demo-api';
import { DemoApiKeys } from './demo-api-keys';
import { DEMO_TOOLS_DELAY } from './demo-answer';

export function provideDemoDeveloperTools(options: { delay: number }): Provider[] {
  return [
    { provide: DEMO_TOOLS_DELAY, useValue: options.delay },
    { provide: ApiKeysGateway, useClass: DemoApiKeys },
    DemoApi,
    { provide: SandboxGateway, useExisting: DemoApi },
    { provide: RequestLogsGateway, useExisting: DemoApi },
  ];
}
