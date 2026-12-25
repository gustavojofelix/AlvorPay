import { Provider } from '@angular/core';
import { CheckoutGateway } from '../checkout-gateway';
import { DEMO_CHECKOUT_DELAY, DemoCheckout } from './demo-checkout';

export function provideDemoCheckout(options: { delay: number }): Provider[] {
  return [
    { provide: DEMO_CHECKOUT_DELAY, useValue: options.delay },
    { provide: CheckoutGateway, useClass: DemoCheckout },
  ];
}
