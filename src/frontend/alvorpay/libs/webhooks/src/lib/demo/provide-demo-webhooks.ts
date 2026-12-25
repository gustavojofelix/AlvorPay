import { Provider } from '@angular/core';
import { WebhooksGateway } from '../webhooks-gateway';
import { DEMO_WEBHOOKS_DELAY, DemoWebhooksGateway } from './demo-webhooks-gateway';

export function provideDemoWebhooks(options: { delay: number }): Provider[] {
  return [
    { provide: DEMO_WEBHOOKS_DELAY, useValue: options.delay },
    { provide: WebhooksGateway, useClass: DemoWebhooksGateway },
  ];
}
