import { Provider } from '@angular/core';
import { BillingGateway } from '../billing/billing-gateway';
import { BusinessGateway } from '../business/business-gateway';
import { TeamGateway } from '../team/team-gateway';
import { DEMO_MERCHANT_DELAY, DemoMerchant } from './demo-merchant';

export function provideDemoMerchant(options: { delay: number }): Provider[] {
  return [
    { provide: DEMO_MERCHANT_DELAY, useValue: options.delay },
    DemoMerchant,
    { provide: BusinessGateway, useExisting: DemoMerchant },
    { provide: TeamGateway, useExisting: DemoMerchant },
    { provide: BillingGateway, useExisting: DemoMerchant },
  ];
}
