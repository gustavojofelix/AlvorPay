import { Component } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Menu } from './menu';
import { MenuItem } from './menu-item';

@Component({
  imports: [Menu, MenuItem],
  template: `
    <ds-menu label="Ações">
      <span dsMenuTrigger>Abrir</span>
      <button dsMenuItem (click)="chosen = 'um'">Um</button>
      <button dsMenuItem (click)="chosen = 'dois'">Dois</button>
    </ds-menu>
  `,
})
class Host {
  chosen = '';
}

describe('Menu', () => {
  let fixture: ComponentFixture<Host>;
  let trigger: HTMLButtonElement;

  beforeEach(async () => {
    fixture = TestBed.createComponent(Host);
    document.body.appendChild(fixture.nativeElement);
    await fixture.whenStable();
    trigger = fixture.nativeElement.querySelector('[aria-haspopup]');
  });

  async function press(key: string): Promise<void> {
    document.activeElement?.dispatchEvent(new KeyboardEvent('keydown', { key, bubbles: true }));
    await fixture.whenStable();
  }

  const isOpen = () => trigger.getAttribute('aria-expanded') === 'true';

  it('moves through the items with the arrow keys, and round the ends', async () => {
    trigger.focus();
    await press('ArrowDown');
    expect(isOpen()).toBe(true);
    expect(document.activeElement?.textContent).toContain('Um');
    await press('ArrowUp');
    expect(document.activeElement?.textContent).toContain('Dois');
    await press('ArrowDown');
    expect(document.activeElement?.textContent).toContain('Um');
  });

  it('closes on Escape and returns the focus', async () => {
    trigger.click();
    await fixture.whenStable();
    await press('Escape');
    expect(isOpen()).toBe(false);
    expect(document.activeElement).toBe(trigger);
  });

  it('closes after a choice and after a click elsewhere', async () => {
    trigger.click();
    await fixture.whenStable();
    fixture.nativeElement.querySelectorAll('[role=menuitem]')[1].click();
    await fixture.whenStable();
    expect(fixture.componentInstance.chosen).toBe('dois');
    expect(isOpen()).toBe(false);

    trigger.click();
    await fixture.whenStable();
    document.body.click();
    await fixture.whenStable();
    expect(isOpen()).toBe(false);
  });
});
