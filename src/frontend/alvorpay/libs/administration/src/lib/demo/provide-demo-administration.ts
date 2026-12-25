import { Provider } from '@angular/core';
import { AuditGateway } from '../audit/audit-gateway';
import { MerchantAdministrationGateway } from '../merchants/merchant-administration-gateway';
import { MonitoringGateway } from '../monitoring/monitoring-gateway';
import { DEMO_ADMINISTRATION_DELAY, DemoAdministration } from './demo-administration';

export function provideDemoAdministration(options: { delay: number }): Provider[] {
  return [
    { provide: DEMO_ADMINISTRATION_DELAY, useValue: options.delay },
    DemoAdministration,
    { provide: AuditGateway, useExisting: DemoAdministration },
    { provide: MerchantAdministrationGateway, useExisting: DemoAdministration },
    { provide: MonitoringGateway, useExisting: DemoAdministration },
  ];
}
