import { ChangeDetectionStrategy, Component, computed, inject, input, output } from '@angular/core';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import {
  MAX_RESOLUTION_LENGTH,
  MonitoringGateway,
  PaymentReview,
  REVIEW_REASON_NAMES,
  describeCode,
} from '@alvorpay/administration';
import { SessionStore } from '@alvorpay/authentication';
import {
  Alert,
  Badge,
  Button,
  Card,
  Field,
  TextArea,
  Toaster,
} from '@alvorpay/design-system/components';
import { OPEN_STATUSES, PaymentStatus } from '@alvorpay/payments';
import { Formatter, I18n } from '@alvorpay/shared/services';
import { Action } from '@alvorpay/shared/ui';
import { REVIEW_TEXTS } from './texts';

/** One review of a payment, with the form that closes it. */
@Component({
  selector: 'op-review',
  imports: [Alert, Badge, Button, Card, Field, ReactiveFormsModule, TextArea],
  templateUrl: './review.html',
  styleUrl: './review.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class Review {
  readonly review = input.required<PaymentReview>();
  readonly paymentStatus = input.required<PaymentStatus>();
  /** Closed here, or found to have changed, so the page must read the payment again. */
  readonly changed = output<void>();
  private readonly gateway = inject(MonitoringGateway);
  private readonly session = inject(SessionStore);
  private readonly toaster = inject(Toaster);
  private readonly i18n = inject(I18n);
  private readonly reasonNames = this.i18n.texts(REVIEW_REASON_NAMES);
  protected readonly format = inject(Formatter);
  protected readonly text = this.i18n.texts(REVIEW_TEXTS);
  protected readonly maxLength = MAX_RESOLUTION_LENGTH;
  protected readonly closing = new Action(() => this.review().id);
  protected readonly resolution = new FormControl('', {
    nonNullable: true,
    validators: ({ value }) => {
      const length = value.trim().length;
      return length > 0 && length <= MAX_RESOLUTION_LENGTH ? null : { length: true };
    },
  });
  protected readonly reason = computed(() =>
    describeCode(this.review().reason, this.reasonNames()),
  );
  protected readonly canClose = computed(() => this.session.can('platform:reviews:write'));
  protected readonly finished = computed(() => !OPEN_STATUSES.includes(this.paymentStatus()));

  protected async close(): Promise<void> {
    this.resolution.markAsTouched();
    if (this.resolution.invalid) {
      return;
    }
    const done = await this.closing.run(
      this.gateway.closeReview(this.review().id, this.resolution.value.trim()),
    );
    if (done) {
      this.toaster.show(this.text().done);
      this.changed.emit();
    }
  }
}
