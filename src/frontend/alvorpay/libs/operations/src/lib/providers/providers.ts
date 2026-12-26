import { ChangeDetectionStrategy, Component, computed, inject } from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import {
  DashboardGateway,
  NOT_IMPLEMENTED,
  ProvidersGateway,
  SIMULATION_ONLY,
} from '@alvorpay/administration';
import { SessionStore } from '@alvorpay/authentication';
import { Alert, Button, Card, Skeleton } from '@alvorpay/design-system/components';
import { PageContainer, PageHeader } from '@alvorpay/design-system/layouts';
import { I18n, usePageTitle } from '@alvorpay/shared/services';
import { ErrorState } from '@alvorpay/shared/ui';
import { MethodRoutes } from '../method-routes/method-routes';
import { ProviderCard } from '../provider-card/provider-card';
import { PROVIDERS_TEXTS } from './texts';

@Component({
  selector: 'op-providers-page',
  imports: [
    Alert,
    Button,
    Card,
    ErrorState,
    MethodRoutes,
    PageContainer,
    PageHeader,
    ProviderCard,
    Skeleton,
  ],
  templateUrl: './providers.html',
  styleUrl: './providers.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ProvidersPage {
  private readonly gateway = inject(ProvidersGateway);
  private readonly dashboard = inject(DashboardGateway);
  private readonly session = inject(SessionStore);
  protected readonly text = inject(I18n).texts(PROVIDERS_TEXTS);
  protected readonly canSeeFigures = computed(() => this.session.can('platform:dashboard:read'));

  protected readonly providers = rxResource({ stream: () => this.gateway.providers() });
  protected readonly figures = rxResource({
    params: () => this.canSeeFigures() || undefined,
    stream: () => this.dashboard.paymentFigures(),
  });
  /** Said only when the answer shows it, so the notice goes away once a real provider is added. */
  protected readonly noneReal = computed(
    () =>
      this.providers.hasValue() &&
      this.providers
        .value()
        .every(
          ({ readiness, isConfigured }) =>
            !isConfigured || readiness === SIMULATION_ONLY || readiness === NOT_IMPLEMENTED,
        ),
  );

  constructor() {
    usePageTitle(() => this.text().title);
  }

  protected reload(): void {
    this.providers.reload();
    this.figures.reload();
  }
}
