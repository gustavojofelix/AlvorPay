import { Component, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { Button } from './button';

@Component({
  imports: [Button],
  template: `<button dsButton [loading]="loading()" (click)="clicks = clicks + 1">Pagar</button>`,
})
class Host {
  readonly loading = signal(false);
  clicks = 0;
}

describe('Button', () => {
  it('ignores clicks while loading, and stays focusable', async () => {
    const fixture = TestBed.createComponent(Host);
    await fixture.whenStable();
    const button: HTMLButtonElement = fixture.nativeElement.querySelector('button');
    button.click();
    fixture.componentInstance.loading.set(true);
    await fixture.whenStable();
    button.click();
    expect(fixture.componentInstance.clicks).toBe(1);
    expect(button.getAttribute('aria-busy')).toBe('true');
    expect(button.disabled).toBe(false);
  });
});
