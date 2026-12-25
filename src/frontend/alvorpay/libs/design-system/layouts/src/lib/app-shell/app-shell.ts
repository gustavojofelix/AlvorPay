import { ViewportScroller } from '@angular/common';
import {
  ChangeDetectionStrategy,
  Component,
  ElementRef,
  effect,
  inject,
  input,
  model,
  viewChild,
} from '@angular/core';

const SPACE_ABOVE_HEADING = 24;

/**
 * Sidebar, top bar and page. On a narrow screen the sidebar becomes a drawer.
 * Mark the parts with `dsShellSidebar` and `dsShellTopBar`.
 */
@Component({
  selector: 'ds-app-shell',
  templateUrl: './app-shell.html',
  styleUrl: './app-shell.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: { '(document:keydown.escape)': 'drawerOpen.set(false)' },
})
export class AppShell {
  readonly skipLabel = input.required<string>();
  readonly closeLabel = input.required<string>();
  readonly drawerOpen = model(false);
  private readonly drawer = viewChild.required<ElementRef<HTMLElement>>('drawer');
  private readonly main = viewChild.required<ElementRef<HTMLElement>>('main');
  private readonly top = viewChild.required<ElementRef<HTMLElement>>('top');
  private returnFocusTo: Element | null = null;

  constructor() {
    // The top bar would cover a heading that a link leads to. Its height depends on what is in it.
    inject(ViewportScroller).setOffset(() => [
      0,
      this.top().nativeElement.offsetHeight + SPACE_ABOVE_HEADING,
    ]);
    effect(() => {
      if (this.drawerOpen()) {
        this.returnFocusTo = document.activeElement;
        this.drawer().nativeElement.focus();
      } else if (this.returnFocusTo instanceof HTMLElement) {
        this.returnFocusTo.focus();
        this.returnFocusTo = null;
      }
    });
  }

  /** A plain `#main` link would leave the current route, because of the base address. */
  protected skipToMain(event: Event): void {
    event.preventDefault();
    this.main().nativeElement.focus();
  }
}
