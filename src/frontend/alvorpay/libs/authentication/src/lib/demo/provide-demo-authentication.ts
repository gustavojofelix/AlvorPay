import { Provider } from '@angular/core';
import { AuthenticationGateway } from '../authentication-gateway';
import {
  DEMO_AUTHENTICATION_DELAY,
  DemoAuthenticationGateway,
} from './demo-authentication-gateway';

export function provideDemoAuthentication(options: { delay: number }): Provider[] {
  return [
    { provide: DEMO_AUTHENTICATION_DELAY, useValue: options.delay },
    { provide: AuthenticationGateway, useClass: DemoAuthenticationGateway },
  ];
}
