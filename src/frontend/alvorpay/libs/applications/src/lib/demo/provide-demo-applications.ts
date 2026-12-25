import { Injectable, InjectionToken, Provider, inject } from '@angular/core';
import { Observable, delay, of } from 'rxjs';
import { Application } from '../application';
import { ApplicationsGateway } from '../applications-gateway';

const DELAY = new InjectionToken<number>('DEMO_APPLICATIONS_DELAY');

@Injectable()
class DemoApplications implements ApplicationsGateway {
  private readonly delay = inject(DELAY);

  list(merchantId: string): Observable<readonly Application[]> {
    const applications = ['Loja online', 'Aplicação móvel'].map((name, index) => ({
      id: `${merchantId}-application-${index + 1}`,
      merchantId,
      name,
    }));
    return this.delay > 0 ? of(applications).pipe(delay(this.delay)) : of(applications);
  }
}

export function provideDemoApplications(options: { delay: number }): Provider[] {
  return [
    { provide: DELAY, useValue: options.delay },
    { provide: ApplicationsGateway, useClass: DemoApplications },
  ];
}
