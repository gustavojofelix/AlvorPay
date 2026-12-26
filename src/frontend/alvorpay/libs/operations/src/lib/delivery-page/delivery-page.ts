import {
  ChangeDetectionStrategy,
  Component,
  computed,
  inject,
  input,
  linkedSignal,
} from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import {
  DeliveriesGateway,
  DeliveryAttempt,
  DeliveryStatus,
  StatusBadge,
  describeCode,
} from '@alvorpay/administration';
import { SessionStore } from '@alvorpay/authentication';
import {
  Alert,
  Badge,
  Button,
  Card,
  CodeBlock,
  ConfirmDialog,
  Skeleton,
  Toaster,
  Tone,
} from '@alvorpay/design-system/components';
import { PageContainer, PageHeader } from '@alvorpay/design-system/layouts';
import { Formatter, I18n, usePageTitle } from '@alvorpay/shared/services';
import { Action, ErrorState } from '@alvorpay/shared/ui';
import { indentJson } from '@alvorpay/shared/utilities';
import { DELIVERY_PAGE_TEXTS } from './texts';

const TONES: Readonly<Record<DeliveryStatus, Tone>> = {
  PENDING: 'warning',
  DELIVERED: 'success',
  DEAD: 'danger',
  CANCELLED: 'neutral',
};

/** One event for one merchant: what was sent, and every attempt to deliver it. */
@Component({
  selector: 'op-delivery-page',
  imports: [
    Alert,
    Badge,
    Button,
    Card,
    CodeBlock,
    ConfirmDialog,
    ErrorState,
    PageContainer,
    PageHeader,
    RouterLink,
    Skeleton,
    StatusBadge,
  ],
  templateUrl: './delivery-page.html',
  styleUrl: './delivery-page.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class DeliveryPage {
  /** From the address. */
  readonly id = input.required<string>();
  private readonly gateway = inject(DeliveriesGateway);
  private readonly session = inject(SessionStore);
  private readonly toaster = inject(Toaster);
  protected readonly format = inject(Formatter);
  protected readonly text = inject(I18n).texts(DELIVERY_PAGE_TEXTS);
  protected readonly tones = TONES;
  protected readonly indentJson = indentJson;
  protected readonly canWrite = computed(() => this.session.can('platform:webhooks:write'));

  protected readonly resource = rxResource({
    params: () => this.id(),
    stream: ({ params }) => this.gateway.delivery(params),
  });
  protected readonly delivery = computed(() =>
    this.resource.hasValue() ? this.resource.value() : null,
  );
  protected readonly newestFirst = computed(() =>
    (this.delivery()?.attempts ?? []).slice().reverse(),
  );
  protected readonly heading = computed(() => this.delivery()?.eventType ?? this.text().title);
  protected readonly breadcrumbs = computed(() => [
    { label: this.text().deliveries, link: '/webhook-deliveries' },
    { label: this.heading() },
  ]);
  protected readonly sending = new Action(this.id);
  protected readonly confirming = linkedSignal({ source: this.id, computation: () => false });

  constructor() {
    usePageTitle(() => this.heading());
  }

  protected async sendAgain(): Promise<void> {
    const done = await this.sending.run(this.gateway.retry(this.id()));
    this.confirming.set(false);
    if (done) {
      this.toaster.show(this.text().sentAgain);
      this.resource.reload();
    }
  }

  protected isAccepted({ responseStatus }: DeliveryAttempt): boolean {
    return responseStatus !== null && responseStatus >= 200 && responseStatus < 300;
  }

  protected describe({ responseStatus, error }: DeliveryAttempt): string {
    const text = this.text();
    if (responseStatus !== null) {
      return text.answered(responseStatus);
    }
    return error === null ? text.unknown : describeCode(error, text.errors);
  }
}
