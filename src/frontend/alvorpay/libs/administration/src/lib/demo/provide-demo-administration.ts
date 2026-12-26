import { Provider } from '@angular/core';
import { AuditGateway } from '../audit/audit-gateway';
import { BillingGateway } from '../billing/billing-gateway';
import { DashboardGateway } from '../dashboard/dashboard-gateway';
import { DeliveriesGateway } from '../deliveries/deliveries-gateway';
import { MerchantAdministrationGateway } from '../merchants/merchant-administration-gateway';
import { MonitoringGateway } from '../monitoring/monitoring-gateway';
import { ProvidersGateway } from '../providers/providers-gateway';
import { ReconciliationGateway } from '../reconciliation/reconciliation-gateway';
import { UsersGateway } from '../users/users-gateway';
import { DEMO_ADMINISTRATION_DELAY, DemoAdministration } from './demo-administration';
import { DemoBilling } from './demo-billing';
import { DemoDashboard } from './demo-dashboard';
import { DemoDeliveries } from './demo-deliveries';
import { DemoProviders } from './demo-providers';
import { DemoReconciliation } from './demo-reconciliation';
import { DemoUsers } from './demo-users';

export function provideDemoAdministration(options: { delay: number }): Provider[] {
  return [
    { provide: DEMO_ADMINISTRATION_DELAY, useValue: options.delay },
    DemoAdministration,
    DemoBilling,
    DemoDeliveries,
    DemoReconciliation,
    { provide: AuditGateway, useExisting: DemoAdministration },
    { provide: MerchantAdministrationGateway, useExisting: DemoAdministration },
    { provide: MonitoringGateway, useExisting: DemoAdministration },
    { provide: BillingGateway, useExisting: DemoBilling },
    { provide: DeliveriesGateway, useExisting: DemoDeliveries },
    { provide: ReconciliationGateway, useExisting: DemoReconciliation },
    { provide: DashboardGateway, useClass: DemoDashboard },
    { provide: ProvidersGateway, useClass: DemoProviders },
    { provide: UsersGateway, useClass: DemoUsers },
  ];
}
