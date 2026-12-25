import { TestBed } from '@angular/core/testing';
import { ToastOutlet } from './toast-outlet';
import { Toaster } from './toaster';

describe('toasts', () => {
  beforeEach(() => vi.useFakeTimers());
  afterEach(() => vi.useRealTimers());

  it('appear, can be dismissed, and disappear by themselves', () => {
    const fixture = TestBed.createComponent(ToastOutlet);
    const toaster = TestBed.inject(Toaster);
    toaster.show('Guardado');
    toaster.show('Falhou', 'danger');
    fixture.detectChanges();
    const outlet: HTMLElement = fixture.nativeElement;
    expect(outlet.textContent).toContain('Guardado');

    outlet.querySelector('button')?.click();
    fixture.detectChanges();
    expect(outlet.textContent).not.toContain('Guardado');
    expect(outlet.textContent).toContain('Falhou');

    vi.advanceTimersByTime(6000);
    expect(toaster.toasts()).toEqual([]);
  });
});
