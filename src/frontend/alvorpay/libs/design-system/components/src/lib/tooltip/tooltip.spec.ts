import { Component } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { Tooltip } from './tooltip';

@Component({ imports: [Tooltip], template: `<button dsTooltip="Uma explicação">?</button>` })
class Host {}

describe('Tooltip', () => {
  it('describes its button while it has focus, and leaves nothing behind', async () => {
    const fixture = TestBed.createComponent(Host);
    await fixture.whenStable();
    const button: HTMLElement = fixture.nativeElement.querySelector('button');
    button.dispatchEvent(new Event('focus'));
    await fixture.whenStable();
    const bubble = document.getElementById(button.getAttribute('aria-describedby') ?? '');
    expect(bubble?.textContent).toContain('Uma explicação');

    button.dispatchEvent(new KeyboardEvent('keydown', { key: 'Escape' }));
    expect(document.querySelector('ds-tooltip-bubble')).toBeNull();
    expect(button.hasAttribute('aria-describedby')).toBe(false);
  });
});
