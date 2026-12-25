import { ChangeDetectionStrategy, Component, inject, input, output } from '@angular/core';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { MAX_NAME_LENGTH } from '@alvorpay/administration';
import { Alert, Button, Field, Input } from '@alvorpay/design-system/components';
import { I18n, defineTranslations } from '@alvorpay/shared/services';

const TEXTS = defineTranslations({
  pt: { invalid: (length: number) => `Escreva um nome com até ${length} caracteres.` },
  en: { invalid: (length) => `Write a name of up to ${length} characters.` },
});

/** Registers something that needs only a name. */
@Component({
  selector: 'mm-name-form',
  imports: [Alert, Button, Field, Input, ReactiveFormsModule],
  templateUrl: './name-form.html',
  styleUrl: './name-form.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class NameForm {
  readonly label = input.required<string>();
  readonly submitLabel = input.required<string>();
  readonly hint = input<string>();
  readonly busy = input(false);
  readonly error = input<string | null>(null);
  readonly submitted = output<string>();
  protected readonly text = inject(I18n).texts(TEXTS);
  protected readonly maxLength = MAX_NAME_LENGTH;
  protected readonly name = new FormControl('', {
    nonNullable: true,
    validators: ({ value }) => {
      const length = value.trim().length;
      return length > 0 && length <= MAX_NAME_LENGTH ? null : { length: true };
    },
  });

  protected submit(): void {
    this.name.markAsTouched();
    if (this.name.valid) {
      this.submitted.emit(this.name.value.trim());
    }
  }
}
