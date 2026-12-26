import {
  ChangeDetectionStrategy,
  Component,
  computed,
  inject,
  input,
  linkedSignal,
  signal,
} from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import { firstValueFrom } from 'rxjs';
import { ApplicationPicker, ApplicationStore } from '@alvorpay/applications';
import { SessionStore } from '@alvorpay/authentication';
import {
  Alert,
  Badge,
  Button,
  Card,
  CodeBlock,
  Skeleton,
  Toaster,
  Tone,
} from '@alvorpay/design-system/components';
import { PageContainer, PageHeader } from '@alvorpay/design-system/layouts';
import { Formatter, I18n, usePageTitle } from '@alvorpay/shared/services';
import { indentJson } from '@alvorpay/shared/utilities';
import { ErrorState, describeError } from '@alvorpay/shared/ui';
import { DeliveryStatusBadge } from '../delivery-status-badge/delivery-status-badge';
import { DeliveryStatus, WebhookAttempt } from '../webhook';
import { WebhooksGateway } from '../webhooks-gateway';
import { DELIVERY_TEXTS } from './texts';

const TONES: Readonly<Record<DeliveryStatus, Tone>> = {
  PENDING: 'warning',
  DELIVERED: 'success',
  DEAD: 'danger',
  CANCELLED: 'neutral',
};

/** One event: what was sent, and every attempt to deliver it. */
@Component({
  selector: 'wh-delivery-page',
  imports: [
    Alert,
    ApplicationPicker,
    Badge,
    Button,
    Card,
    CodeBlock,
    DeliveryStatusBadge,
    ErrorState,
    PageContainer,
    PageHeader,
    Skeleton,
  ],
  templateUrl: './delivery-page.html',
  styleUrl: './delivery-page.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class DeliveryPage {
  /** From the address. */
  readonly id = input.required<string>();
  private readonly gateway = inject(WebhooksGateway);
  private readonly toaster = inject(Toaster);
  private readonly i18n = inject(I18n);
  private readonly session = inject(SessionStore);
  protected readonly canWrite = computed(() => this.session.can('webhooks:write'));
  protected readonly applicationId = inject(ApplicationStore).selectedId;
  protected readonly format = inject(Formatter);
  protected readonly text = this.i18n.texts(DELIVERY_TEXTS);
  protected readonly tones = TONES;
  protected readonly indentJson = indentJson;

  protected readonly resource = rxResource({
    params: () => {
      const applicationId = this.applicationId();
      return applicationId ? { applicationId, id: this.id() } : undefined;
    },
    stream: ({ params }) => this.gateway.delivery(params.applicationId, params.id),
  });
  protected readonly delivery = computed(() =>
    this.resource.hasValue() ? this.resource.value() : null,
  );
  protected readonly newestFirst = computed(() =>
    (this.delivery()?.attempts ?? []).slice().reverse(),
  );
  protected readonly heading = computed(() => this.delivery()?.eventType ?? this.text().title);
  protected readonly breadcrumbs = computed(() => [
    { label: this.text().webhooks, link: '/webhooks' },
    { label: this.heading() },
  ]);
  protected readonly sending = signal(false);
  protected readonly sendError = linkedSignal({
    source: this.delivery,
    computation: (): string | null => null,
  });

  constructor() {
    usePageTitle(() => this.heading());
  }

  protected async sendAgain(): Promise<void> {
    const applicationId = this.applicationId();
    if (!applicationId || this.sending()) {
      return;
    }
    this.sending.set(true);
    this.sendError.set(null);
    try {
      await firstValueFrom(this.gateway.sendAgain(applicationId, this.id()), {
        defaultValue: undefined,
      });
      this.toaster.show(this.text().sentAgain);
      this.resource.reload();
    } catch (error) {
      this.sendError.set(describeError(error, this.i18n));
    } finally {
      this.sending.set(false);
    }
  }

  protected isAccepted({ responseStatus }: WebhookAttempt): boolean {
    return responseStatus !== null && responseStatus >= 200 && responseStatus < 300;
  }

  protected describe({ responseStatus, error }: WebhookAttempt): string {
    const text = this.text();
    if (responseStatus !== null) {
      return text.answered(responseStatus);
    }
    // The backend can add codes, so an unknown one is shown as it is.
    const known: Readonly<Record<string, string>> = text.errors;
    return error === null ? text.unknown : Object.hasOwn(known, error) ? known[error] : error;
  }
}
