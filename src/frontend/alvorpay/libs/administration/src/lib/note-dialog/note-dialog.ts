import {
  ChangeDetectionStrategy,
  Component,
  booleanAttribute,
  effect,
  inject,
  input,
  model,
  output,
} from '@angular/core';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { Alert, Button, Dialog, Field, TextArea } from '@alvorpay/design-system/components';
import { I18n, defineTranslations } from '@alvorpay/shared/services';

const TEXTS = defineTranslations({
  pt: {
    cancel: 'Cancelar',
    invalid: (length: number) => `Escreva entre 1 e ${length} caracteres.`,
  },
  en: { cancel: 'Cancel', invalid: (length) => `Write between 1 and ${length} characters.` },
});

let nextId = 0;

/**
 * Asks for an explanation before an action that must have one. The content says what will happen.
 * The caller closes it after confirming.
 */
@Component({
  selector: 'adm-note-dialog',
  imports: [Alert, Button, Dialog, Field, ReactiveFormsModule, TextArea],
  templateUrl: './note-dialog.html',
  styleUrl: './note-dialog.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class NoteDialog {
  readonly open = model(false);
  readonly heading = input.required<string>();
  readonly label = input.required<string>();
  readonly hint = input<string>();
  readonly confirmLabel = input.required<string>();
  readonly maxLength = input.required<number>();
  readonly destructive = input(false, { transform: booleanAttribute });
  readonly busy = input(false);
  readonly error = input<string | null>(null);
  readonly confirmed = output<string>();
  protected readonly formId = `adm-note-${nextId++}`;
  protected readonly text = inject(I18n).texts(TEXTS);
  protected readonly note = new FormControl('', {
    nonNullable: true,
    validators: ({ value }) => {
      const length = value.trim().length;
      return length > 0 && length <= this.maxLength() ? null : { length: true };
    },
  });

  constructor() {
    effect(() => {
      if (this.open()) {
        this.note.reset();
      }
    });
  }

  protected submit(): void {
    this.note.markAsTouched();
    if (this.note.valid) {
      this.confirmed.emit(this.note.value.trim());
    }
  }
}
