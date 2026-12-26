import { Injectable, inject, signal } from '@angular/core';
import { EnvironmentResponse } from '@alvorpay/shared/api-contract';
import { APP_CONFIG } from './app-config.token';
import { Api } from './http/api';

/**
 * Whether the payments behind this page are simulated. Only the server knows: the same build runs
 * against the sandbox and against production.
 */
@Injectable({ providedIn: 'root' })
export class Simulation {
  private readonly answer = signal<boolean | null>(null);
  /** Null until the server answered. */
  readonly active = this.answer.asReadonly();

  constructor() {
    if (inject(APP_CONFIG).demonstration) {
      return;
    }
    inject(Api)
      .get<EnvironmentResponse>('/environment')
      .subscribe({
        next: ({ simulatesPayments }) => this.answer.set(simulatesPayments),
        // The page itself reports a server that cannot be reached.
        error: () => undefined,
      });
  }
}
