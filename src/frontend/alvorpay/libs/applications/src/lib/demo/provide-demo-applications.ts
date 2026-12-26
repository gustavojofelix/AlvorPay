import { Injectable, InjectionToken, Provider, inject } from '@angular/core';
import { Observable, defer, delay, of } from 'rxjs';
import { ApiError } from '@alvorpay/shared/models';
import { Clock } from '@alvorpay/shared/services';
import { Application, ApplicationStatus } from '../application';
import { ApplicationChange, ApplicationsGateway } from '../applications-gateway';

const DELAY = new InjectionToken<number>('DEMO_APPLICATIONS_DELAY');

/** Changes last until the page is reloaded. */
@Injectable()
class DemoApplications implements ApplicationsGateway {
  private readonly delay = inject(DELAY);
  private readonly clock = inject(Clock);
  private readonly merchants = new Map<string, readonly Application[]>();

  list(merchantId: string): Observable<readonly Application[]> {
    return this.answer(() => this.applicationsOf(merchantId));
  }

  create(merchantId: string, name: string): Observable<string> {
    return this.answer(() => {
      const applications = this.applicationsOf(merchantId);
      const created = this.invent(merchantId, applications.length + 1, name);
      this.merchants.set(merchantId, [...applications, created]);
      return created.id;
    });
  }

  update(merchantId: string, id: string, change: ApplicationChange): Observable<void> {
    return this.change(merchantId, id, change);
  }

  changeStatus(merchantId: string, id: string, status: ApplicationStatus): Observable<void> {
    return this.change(merchantId, id, { status });
  }

  private change(merchantId: string, id: string, change: Partial<Application>): Observable<void> {
    return this.answer(() => {
      const applications = this.applicationsOf(merchantId);
      if (!applications.some((application) => application.id === id)) {
        throw new ApiError('not-found');
      }
      this.merchants.set(
        merchantId,
        applications.map((application) =>
          application.id === id ? { ...application, ...change } : application,
        ),
      );
    });
  }

  private applicationsOf(merchantId: string): readonly Application[] {
    const known =
      this.merchants.get(merchantId) ??
      ['Loja online', 'Aplicação móvel'].map((name, index) =>
        this.invent(merchantId, index + 1, name),
      );
    this.merchants.set(merchantId, known);
    return known;
  }

  private invent(merchantId: string, number: number, name: string): Application {
    return {
      id: `${merchantId}-application-${number}`,
      merchantId,
      name,
      description: null,
      status: 'ACTIVE',
      paymentMethods: [],
      activeKeys: 0,
      createdAt: this.clock.now().toISOString(),
    };
  }

  private answer<T>(create: () => T): Observable<T> {
    const answer = defer(() => of(create()));
    return this.delay > 0 ? answer.pipe(delay(this.delay)) : answer;
  }
}

export function provideDemoApplications(options: { delay: number }): Provider[] {
  return [
    { provide: DELAY, useValue: options.delay },
    { provide: ApplicationsGateway, useClass: DemoApplications },
  ];
}
