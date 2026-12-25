import { TestBed } from '@angular/core/testing';
import { Icon } from './icon';
import { ICONS, IconName } from './icon-registry';

describe('Icon', () => {
  it.each(Object.keys(ICONS) as IconName[])('draws %s and hides it from screen readers', (name) => {
    const fixture = TestBed.createComponent(Icon);
    fixture.componentRef.setInput('name', name);
    fixture.detectChanges();
    const host: HTMLElement = fixture.nativeElement;
    expect(host.getAttribute('aria-hidden')).toBe('true');
    expect(host.querySelector('svg')?.childElementCount).toBeGreaterThan(0);
  });
});
