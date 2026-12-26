import {
  ChangeDetectionStrategy,
  Component,
  computed,
  inject,
  input,
  linkedSignal,
  output,
} from '@angular/core';
import {
  MAX_VERIFICATION_NOTE_LENGTH,
  Merchant,
  MerchantAdministrationGateway,
  NoteDialog,
  StatusBadge,
} from '@alvorpay/administration';
import { SessionStore } from '@alvorpay/authentication';
import { Alert, Button, Card, ConfirmDialog, Toaster } from '@alvorpay/design-system/components';
import { I18n } from '@alvorpay/shared/services';
import { Action } from '@alvorpay/shared/ui';
import { VERIFICATION_TEXTS } from './texts';

/** Whether staff checked the business, and the decision when the merchant asked for one. */
@Component({
  selector: 'mm-verification',
  imports: [Alert, Button, Card, ConfirmDialog, NoteDialog, StatusBadge],
  templateUrl: './verification.html',
  styleUrl: './verification.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class Verification {
  readonly merchant = input.required<Merchant>();
  readonly changed = output<void>();
  private readonly gateway = inject(MerchantAdministrationGateway);
  private readonly session = inject(SessionStore);
  private readonly toaster = inject(Toaster);
  private readonly merchantId = computed(() => this.merchant().id);
  protected readonly text = inject(I18n).texts(VERIFICATION_TEXTS);
  protected readonly maxLength = MAX_VERIFICATION_NOTE_LENGTH;
  protected readonly canWrite = computed(() => this.session.can('platform:merchants:write'));
  protected readonly deciding = new Action(this.merchantId);
  protected readonly question = linkedSignal({
    source: this.merchantId,
    computation: (): 'accept' | 'reject' | null => null,
  });

  protected ask(question: 'accept' | 'reject'): void {
    this.deciding.clear();
    this.question.set(question);
  }

  protected async decide(accepted: boolean, note: string | null): Promise<void> {
    const request = this.gateway.decideVerification(this.merchantId(), accepted, note);
    if (await this.deciding.run(request)) {
      this.question.set(null);
      this.toaster.show(accepted ? this.text().accepted : this.text().rejected);
      this.changed.emit();
    }
  }
}
