import { TestBed } from '@angular/core/testing';
import { Tabs } from './tabs';

describe('Tabs', () => {
  it('selects with the arrow keys, and keeps one tab in the tab order', async () => {
    const fixture = TestBed.createComponent(Tabs);
    fixture.componentRef.setInput('label', 'Exemplo');
    fixture.componentRef.setInput('selected', 'a');
    fixture.componentRef.setInput('tabs', [
      { value: 'a', label: 'A' },
      { value: 'b', label: 'B' },
    ]);
    await fixture.whenStable();
    const tabs: HTMLElement[] = Array.from(fixture.nativeElement.querySelectorAll('[role=tab]'));
    tabs[0].dispatchEvent(new KeyboardEvent('keydown', { key: 'ArrowLeft' }));
    await fixture.whenStable();
    expect(fixture.componentInstance.selected()).toBe('b');
    expect(tabs.map((tab) => tab.tabIndex)).toEqual([-1, 0]);
    expect(
      fixture.nativeElement.querySelector('[role=tabpanel]').getAttribute('aria-labelledby'),
    ).toBe(tabs[1].id);
  });
});
