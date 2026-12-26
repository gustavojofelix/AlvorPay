import { Provider } from '@angular/core';
import { AuditGateway } from './audit/audit-gateway';
import { HttpAudit } from './audit/http-audit';
import { BillingGateway } from './billing/billing-gateway';
import { HttpBilling } from './billing/http-billing';
import { DashboardGateway } from './dashboard/dashboard-gateway';
import { HttpDashboard } from './dashboard/http-dashboard';
import { DeliveriesGateway } from './deliveries/deliveries-gateway';
import { HttpDeliveries } from './deliveries/http-deliveries';
import { HttpMerchantAdministration } from './merchants/http-merchant-administration';
import { MerchantAdministrationGateway } from './merchants/merchant-administration-gateway';
import { HttpMonitoring } from './monitoring/http-monitoring';
import { MonitoringGateway } from './monitoring/monitoring-gateway';
import { HttpProviders } from './providers/http-providers';
import { ProvidersGateway } from './providers/providers-gateway';
import { HttpReconciliation } from './reconciliation/http-reconciliation';
import { ReconciliationGateway } from './reconciliation/reconciliation-gateway';
import { HttpUsers } from './users/http-users';
import { UsersGateway } from './users/users-gateway';

/** Everything that staff do, through the API of AlvorPay. */
export function provideHttpAdministration(): Provider[] {
  return [
    { provide: AuditGateway, useClass: HttpAudit },
    { provide: BillingGateway, useClass: HttpBilling },
    { provide: DashboardGateway, useClass: HttpDashboard },
    { provide: DeliveriesGateway, useClass: HttpDeliveries },
    { provide: MerchantAdministrationGateway, useClass: HttpMerchantAdministration },
    { provide: MonitoringGateway, useClass: HttpMonitoring },
    { provide: ProvidersGateway, useClass: HttpProviders },
    { provide: ReconciliationGateway, useClass: HttpReconciliation },
    { provide: UsersGateway, useClass: HttpUsers },
  ];
}
