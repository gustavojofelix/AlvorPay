import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { parseRichText } from './parse-rich-text';

@Component({
  selector: 'doc-rich-text',
  imports: [RouterLink],
  templateUrl: './rich-text.html',
  styleUrl: './rich-text.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class RichText {
  readonly source = input.required<string>();
  protected readonly parts = computed(() => parseRichText(this.source()));
}
