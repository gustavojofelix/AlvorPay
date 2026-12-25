import {
  ChangeDetectionStrategy,
  Component,
  ElementRef,
  computed,
  input,
  model,
  viewChildren,
} from '@angular/core';
import { Option } from '../forms/option';

let nextId = 0;

/** Tabs over one panel. The content shows whatever belongs to the selected tab. */
@Component({
  selector: 'ds-tabs',
  templateUrl: './tabs.html',
  styleUrl: './tabs.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class Tabs {
  readonly tabs = input.required<readonly Option[]>();
  readonly label = input.required<string>();
  readonly selected = model.required<string>();
  protected readonly id = `ds-tabs-${nextId++}`;
  protected readonly selectedIndex = computed(() =>
    this.tabs().findIndex((tab) => tab.value === this.selected()),
  );
  private readonly buttons = viewChildren<ElementRef<HTMLButtonElement>>('tab');

  protected handleKey(event: KeyboardEvent): void {
    const count = this.tabs().length;
    const targets: Readonly<Record<string, number>> = {
      ArrowRight: (this.selectedIndex() + 1) % count,
      ArrowLeft: (this.selectedIndex() - 1 + count) % count,
      Home: 0,
      End: count - 1,
    };
    const target = targets[event.key];
    if (target !== undefined) {
      event.preventDefault();
      this.selected.set(this.tabs()[target].value);
      this.buttons()[target].nativeElement.focus();
    }
  }
}
