import { Provider } from '@angular/core';
import { AuthenticationGateway } from '../authentication-gateway';
import {
  DEMO_AUTHENTICATION_DELAY,
  DEMO_MERCHANT_SESSION,
  DEMO_SESSION,
  DEMO_STAFF_SESSION,
  DemoAuthenticationGateway,
} from './demo-authentication-gateway';

export function provideDemoAuthentication(options: { delay: number; staff?: boolean }): Provider[] {
  return [
    { provide: DEMO_AUTHENTICATION_DELAY, useValue: options.delay },
    { provide: DEMO_SESSION, useValue: options.staff ? DEMO_STAFF_SESSION : DEMO_MERCHANT_SESSION },
    { provide: AuthenticationGateway, useClass: DemoAuthenticationGateway },
  ];
}
