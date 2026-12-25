import { Injectable, computed, inject, signal } from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import { SessionStore } from '@alvorpay/authentication';
import { ApplicationsGateway } from './applications-gateway';

/** The application that the developer pages show. The choice holds while moving between them. */
@Injectable({ providedIn: 'root' })
export class ApplicationStore {
  private readonly gateway = inject(ApplicationsGateway);
  private readonly session = inject(SessionStore);
  private readonly chosenId = signal<string | null>(null);

  readonly resource = rxResource({
    params: () => this.session.merchant()?.id,
    stream: ({ params: merchantId }) => this.gateway.list(merchantId),
  });
  readonly applications = computed(() => (this.resource.hasValue() ? this.resource.value() : []));
  /** Null while loading, after an error, and for a merchant without applications. */
  readonly selected = computed(
    () =>
      this.applications().find((application) => application.id === this.chosenId()) ??
      this.applications()[0] ??
      null,
  );
  readonly selectedId = computed(() => this.selected()?.id);

  choose(id: string): void {
    this.chosenId.set(id);
  }
}
