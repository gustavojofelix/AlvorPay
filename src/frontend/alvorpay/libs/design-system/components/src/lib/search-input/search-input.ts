import {
  ChangeDetectionStrategy,
  Component,
  ElementRef,
  inject,
  input,
  model,
  viewChild,
} from '@angular/core';
import { Icon } from '@alvorpay/design-system/icons';
import { I18n } from '@alvorpay/shared/services';
import { ValueControl, provideValueControl } from '../forms/value-control';
import { IconButton } from '../icon-button/icon-button';
import { COMPONENTS_TEXT } from '../text';

@Component({
  selector: 'ds-search-input',
  imports: [Icon, IconButton],
  templateUrl: './search-input.html',
  styleUrl: './search-input.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [provideValueControl(() => SearchInput)],
})
export class SearchInput extends ValueControl<string> {
  override readonly value = model('');
  protected override readonly emptyValue = '';
  /** What can be searched. Also used as the placeholder. */
  readonly label = input.required<string>();
  protected readonly text = inject(I18n).texts(COMPONENTS_TEXT);
  private readonly control = viewChild.required<ElementRef<HTMLInputElement>>('control');

  protected clear(): void {
    this.change('');
    this.control().nativeElement.focus();
  }
}
