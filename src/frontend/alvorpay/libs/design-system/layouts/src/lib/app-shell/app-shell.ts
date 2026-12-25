import {
  ChangeDetectionStrategy,
  Component,
  ElementRef,
  effect,
  input,
  model,
  viewChild,
} from '@angular/core';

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
  private returnFocusTo: Element | null = null;

  constructor() {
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
