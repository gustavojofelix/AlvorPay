import { ChangeDetectionStrategy, Component, computed, inject, input, output } from '@angular/core';
import { Button, EmptyState } from '@alvorpay/design-system/components';
import { IconName } from '@alvorpay/design-system/icons';
import { ApiErrorKind } from '@alvorpay/shared/models';
import { I18n, toApiError } from '@alvorpay/shared/services';
import { describeError } from './error-code-texts';
import { ERROR_TEXTS } from './error-texts';

const ICONS_BY_KIND: Partial<Record<ApiErrorKind, IconName>> = {
  forbidden: 'forbidden',
  offline: 'offline',
  'not-integrated': 'planned',
};
const RETRY_CANNOT_HELP: readonly ApiErrorKind[] = ['forbidden', 'not-found', 'not-integrated'];

/** Shown in place of content that could not be loaded. */
@Component({
  selector: 'sh-error-state',
  imports: [Button, EmptyState],
  templateUrl: './error-state.html',
  styleUrl: './error-state.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: { role: 'alert' },
})
export class ErrorState {
  readonly error = input.required<unknown>();
  readonly retried = output<void>();
  private readonly i18n = inject(I18n);
  protected readonly text = this.i18n.texts(ERROR_TEXTS);
  protected readonly description = computed(() => describeError(this.error(), this.i18n));
  protected readonly details = computed(() => toApiError(this.error()));
  protected readonly icon = computed(() => ICONS_BY_KIND[this.details().kind] ?? 'warning');
  protected readonly canRetry = computed(() => !RETRY_CANNOT_HELP.includes(this.details().kind));
}
