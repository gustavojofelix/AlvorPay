import { Provider } from '@angular/core';
import { PaymentReportsGateway } from '../payment-reports-gateway';
import { PaymentsGateway } from '../payments-gateway';
import { DEMO_DELAY, DemoPaymentsGateway } from './demo-payments-gateway';

export function provideDemoPayments(options: { delay: number }): Provider[] {
  return [
    { provide: DEMO_DELAY, useValue: options.delay },
    DemoPaymentsGateway,
    { provide: PaymentsGateway, useExisting: DemoPaymentsGateway },
    { provide: PaymentReportsGateway, useExisting: DemoPaymentsGateway },
  ];
}
