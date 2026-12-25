import {
  ChangeDetectionStrategy,
  Component,
  ElementRef,
  afterNextRender,
  contentChildren,
  inject,
  input,
  Injector,
  signal,
  viewChild,
} from '@angular/core';
import { MenuItem } from './menu-item';

let nextId = 0;

/**
 * A button that opens a list of actions. Mark the content of the button with `dsMenuTrigger`
 * and use `dsMenuItem` for each action.
 */
@Component({
  selector: 'ds-menu',
  templateUrl: './menu.html',
  styleUrl: './menu.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: {
    '(document:click)': 'closeWhenOutside($event)',
    '(focusout)': 'closeWhenFocusLeaves($event)',
    '(keydown)': 'handleKey($event)',
  },
})
export class Menu {
  /** Names the button and the list for screen readers. */
  readonly label = input.required<string>();
  readonly align = input<'start' | 'end'>('end');
  readonly items = contentChildren(MenuItem, { descendants: true });
  protected readonly open = signal(false);
  protected readonly listId = `ds-menu-${nextId++}`;
  private readonly host = inject<ElementRef<HTMLElement>>(ElementRef);
  private readonly injector = inject(Injector);
  private readonly trigger = viewChild.required<ElementRef<HTMLButtonElement>>('trigger');

  protected toggle(): void {
    if (this.open()) {
      this.close();
    } else {
      this.show(0);
    }
  }

  protected close(): void {
    this.open.set(false);
    this.trigger().nativeElement.focus();
  }

  protected closeWhenOutside(event: Event): void {
    if (!event.composedPath().includes(this.host.nativeElement)) {
      this.open.set(false);
    }
  }

  protected closeWhenFocusLeaves(event: FocusEvent): void {
    const next = event.relatedTarget;
    if (next instanceof Node && !this.host.nativeElement.contains(next)) {
      this.open.set(false);
    }
  }

  protected handleKey(event: KeyboardEvent): void {
    const last = this.items().length - 1;
    if (!this.open()) {
      if (event.key === 'ArrowDown' || event.key === 'ArrowUp') {
        event.preventDefault();
        this.show(event.key === 'ArrowDown' ? 0 : last);
      }
      return;
    }
    const current = this.items().findIndex((item) => item.hasFocus());
    switch (event.key) {
      case 'Escape':
        event.stopPropagation();
        this.close();
        return;
      case 'ArrowDown':
        this.focusItem(current === last ? 0 : current + 1);
        break;
      case 'ArrowUp':
        this.focusItem(current <= 0 ? last : current - 1);
        break;
      case 'Home':
        this.focusItem(0);
        break;
      case 'End':
        this.focusItem(last);
        break;
      default:
        return;
    }
    event.preventDefault();
  }

  private show(focusIndex: number): void {
    this.open.set(true);
    afterNextRender(() => this.focusItem(focusIndex), { injector: this.injector });
  }

  private focusItem(index: number): void {
    this.items()[index]?.focus();
  }
}
