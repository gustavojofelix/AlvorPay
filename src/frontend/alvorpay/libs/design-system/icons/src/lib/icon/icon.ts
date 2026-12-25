import {
  ChangeDetectionStrategy,
  Component,
  DOCUMENT,
  ElementRef,
  effect,
  inject,
  input,
  viewChild,
} from '@angular/core';
import { ICONS, IconName } from './icon-registry';

const SVG = 'http://www.w3.org/2000/svg';

/**
 * Decorative. Put the meaning in text beside it, or in the label of the button around it.
 *
 * It draws the plain data of the `lucide` package. `@lucide/angular` compiles every one of its
 * icons when it loads, which adds almost half a minute to each test run.
 */
@Component({
  selector: 'ds-icon',
  templateUrl: './icon.html',
  styleUrl: './icon.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: { '[class]': 'size()', 'aria-hidden': 'true' },
})
export class Icon {
  readonly name = input.required<IconName>();
  readonly size = input<'sm' | 'md' | 'lg'>('md');
  private readonly document = inject(DOCUMENT);
  private readonly drawing = viewChild.required<ElementRef<SVGSVGElement>>('drawing');

  constructor() {
    effect(() => {
      const shapes = ICONS[this.name()].map(([tag, attributes]) => {
        const shape = this.document.createElementNS(SVG, tag);
        for (const [name, value] of Object.entries(attributes)) {
          shape.setAttribute(name, String(value));
        }
        return shape;
      });
      this.drawing().nativeElement.replaceChildren(...shapes);
    });
  }
}
