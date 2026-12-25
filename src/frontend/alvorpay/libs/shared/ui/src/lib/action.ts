import { computed, inject, linkedSignal, signal } from '@angular/core';
import { Observable, firstValueFrom } from 'rxjs';
import { ApiErrorKind } from '@alvorpay/shared/models';
import { I18n, toApiError } from '@alvorpay/shared/services';
import { ERROR_TEXTS } from './error-state/error-texts';

/**
 * One change that a page can ask for: whether it is running, and why it failed.
 * Create it with the page. When its owner changes, such as the merchant shown, the error goes too.
 */
export class Action {
  private readonly texts = inject(I18n).texts(ERROR_TEXTS);
  private readonly running = signal(false);
  private readonly failure = linkedSignal({
    source: () => this.owner(),
    computation: (): ApiErrorKind | null => null,
  });

  readonly busy = this.running.asReadonly();
  readonly error = computed(() => {
    const kind = this.failure();
    return kind && this.texts().kinds[kind];
  });

  constructor(private readonly owner: () => unknown = () => null) {}

  /** Null when it failed, was already running, or another owner was opened in the meantime. */
  async run<T>(change: Observable<T>): Promise<{ readonly value: T } | null> {
    if (this.running()) {
      return null;
    }
    const owner = this.owner();
    this.running.set(true);
    this.failure.set(null);
    try {
      const value = await firstValueFrom(change, { defaultValue: undefined as T });
      return this.owner() === owner ? { value } : null;
    } catch (error) {
      if (this.owner() === owner) {
        this.failure.set(toApiError(error).kind);
      }
      return null;
    } finally {
      this.running.set(false);
    }
  }

  clear(): void {
    this.failure.set(null);
  }
}
