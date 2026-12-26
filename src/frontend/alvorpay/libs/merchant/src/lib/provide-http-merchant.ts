import { Provider } from '@angular/core';
import { BillingGateway } from './billing/billing-gateway';
import { HttpBilling } from './billing/http-billing';
import { BusinessGateway } from './business/business-gateway';
import { HttpBusiness } from './business/http-business';
import { HttpTeam } from './team/http-team';
import { TeamGateway } from './team/team-gateway';

export function provideHttpMerchant(): Provider[] {
  return [
    { provide: BusinessGateway, useClass: HttpBusiness },
    { provide: TeamGateway, useClass: HttpTeam },
    { provide: BillingGateway, useClass: HttpBilling },
  ];
}
