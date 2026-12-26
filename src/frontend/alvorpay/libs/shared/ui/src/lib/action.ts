import { computed, inject, linkedSignal, signal } from '@angular/core';
import { Observable, firstValueFrom } from 'rxjs';
import { I18n } from '@alvorpay/shared/services';
import { describeError } from './error-state/error-code-texts';

/**
 * One change that a page can ask for: whether it is running, and why it failed.
 * Create it with the page. When its owner changes, such as the merchant shown, the error goes too.
 */
export class Action {
  private readonly i18n = inject(I18n);
  private readonly running = signal(false);
  private readonly failure = linkedSignal({
    source: () => this.owner(),
    computation: (): { readonly cause: unknown } | null => null,
  });

  readonly busy = this.running.asReadonly();
  readonly error = computed(() => {
    const failure = this.failure();
    return failure && describeError(failure.cause, this.i18n);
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
        this.failure.set({ cause: error });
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
