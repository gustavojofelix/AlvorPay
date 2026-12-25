import {
  ComponentRef,
  Directive,
  ElementRef,
  OnDestroy,
  ViewContainerRef,
  inject,
  input,
} from '@angular/core';
import { TooltipBubble } from './tooltip-bubble';

const SPACE_ABOVE = 72;
/** Half of the widest bubble plus a margin, so that it never leaves the window. */
const SPACE_BESIDE = 160;
let nextId = 0;

/** A short explanation on hover and focus. Put it on something that can take focus. */
@Directive({
  selector: '[dsTooltip]',
  host: {
    '(mouseenter)': 'show()',
    '(focus)': 'show()',
    '(mouseleave)': 'hide()',
    '(blur)': 'hide()',
    '(keydown.escape)': 'hide()',
  },
})
export class Tooltip implements OnDestroy {
  readonly text = input.required<string>({ alias: 'dsTooltip' });
  private readonly container = inject(ViewContainerRef);
  private readonly host = inject<ElementRef<HTMLElement>>(ElementRef).nativeElement;
  private readonly id = `ds-tooltip-${nextId++}`;
  private bubble: ComponentRef<TooltipBubble> | null = null;

  ngOnDestroy(): void {
    this.hide();
  }

  protected show(): void {
    if (this.bubble) {
      return;
    }
    const box = this.host.getBoundingClientRect();
    const below = box.top < SPACE_ABOVE;
    const centre = box.left + box.width / 2;
    const bubble = this.container.createComponent(TooltipBubble);
    bubble.setInput('id', this.id);
    bubble.setInput('text', this.text());
    bubble.setInput('x', Math.max(SPACE_BESIDE, Math.min(centre, innerWidth - SPACE_BESIDE)));
    bubble.setInput('y', below ? box.bottom : box.top);
    bubble.setInput('below', below);
    // Outside the page flow, where no parent can clip it.
    document.body.appendChild(bubble.location.nativeElement);
    this.host.setAttribute('aria-describedby', this.id);
    this.bubble = bubble;
  }

  protected hide(): void {
    this.bubble?.destroy();
    this.bubble = null;
    this.host.removeAttribute('aria-describedby');
  }
}
