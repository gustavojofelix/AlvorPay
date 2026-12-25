import { Injectable, Provider } from '@angular/core';
import { Observable, throwError } from 'rxjs';
import { ApiError } from '@alvorpay/shared/models';
import { AuditGateway } from './audit/audit-gateway';
import { MerchantAdministrationGateway } from './merchants/merchant-administration-gateway';
import { MonitoringGateway } from './monitoring/monitoring-gateway';

const notIntegrated = (): Observable<never> => throwError(() => new ApiError('not-integrated'));

@Injectable()
class UnavailableAdministration
  implements AuditGateway, MerchantAdministrationGateway, MonitoringGateway
{
  readonly entries = notIntegrated;
  readonly merchants = notIntegrated;
  readonly merchant = notIntegrated;
  readonly register = notIntegrated;
  readonly changeStatus = notIntegrated;
  readonly changePaymentMethod = notIntegrated;
  readonly applications = notIntegrated;
  readonly registerApplication = notIntegrated;
  readonly overview = notIntegrated;
  readonly payments = notIntegrated;
  readonly payment = notIntegrated;
  readonly openReviews = notIntegrated;
  readonly closeReview = notIntegrated;
  readonly providers = notIntegrated;
}

/** For production until the backend exists. */
export function provideUnavailableAdministration(): Provider[] {
  return [
    { provide: AuditGateway, useClass: UnavailableAdministration },
    { provide: MerchantAdministrationGateway, useClass: UnavailableAdministration },
    { provide: MonitoringGateway, useClass: UnavailableAdministration },
  ];
}
