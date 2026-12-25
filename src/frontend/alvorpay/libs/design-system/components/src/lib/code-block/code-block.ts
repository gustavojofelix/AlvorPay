import {
  ChangeDetectionStrategy,
  Component,
  booleanAttribute,
  computed,
  inject,
  input,
  signal,
} from '@angular/core';
import { I18n } from '@alvorpay/shared/services';
import { IconButton } from '../icon-button/icon-button';
import { COMPONENTS_TEXT } from '../text';
import { tokenise } from './tokenise';

/** Code or an API message, with a button that copies all of it. */
@Component({
  selector: 'ds-code-block',
  imports: [IconButton],
  templateUrl: './code-block.html',
  styleUrl: './code-block.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class CodeBlock {
  readonly code = input.required<string>();
  /** What the code is, such as "Resposta" or "cURL". */
  readonly label = input.required<string>();
  /** Shows a long value whole instead of scrolling. */
  readonly wrap = input(false, { transform: booleanAttribute });
  protected readonly text = inject(I18n).texts(COMPONENTS_TEXT);
  protected readonly tokens = computed(() => tokenise(this.code()));
  /** The code that was last copied or refused, so that new code starts without a message. */
  private readonly result = signal<{ readonly code: string; readonly copied: boolean } | null>(
    null,
  );
  protected readonly copied = computed(() => {
    const result = this.result();
    return result?.code === this.code() ? result.copied : null;
  });

  protected async copy(): Promise<void> {
    const code = this.code();
    try {
      // Browsers offer no clipboard on pages without https.
      await navigator.clipboard.writeText(code);
      this.result.set({ code, copied: true });
    } catch {
      this.result.set({ code, copied: false });
    }
  }
}
