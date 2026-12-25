import { TestBed } from '@angular/core/testing';
import { ApiError } from '@alvorpay/shared/models';
import { ErrorState } from './error-state';

describe('ErrorState', () => {
  async function render(error: unknown) {
    localStorage.clear();
    const fixture = TestBed.createComponent(ErrorState);
    fixture.componentRef.setInput('error', error);
    await fixture.whenStable();
    return { fixture, root: fixture.nativeElement as HTMLElement };
  }

  it('offers another try, and the reference for support', async () => {
    const { fixture, root } = await render(new ApiError('unavailable', null, 'trace-1'));
    const retried = vi.fn();
    fixture.componentInstance.retried.subscribe(retried);
    root.querySelector('button')?.click();
    expect(retried).toHaveBeenCalledTimes(1);
    expect(root.textContent).toContain('trace-1');
  });

  it('offers no retry where it cannot help', async () => {
    const { root } = await render(new ApiError('not-integrated'));
    expect(root.querySelector('button')).toBeNull();
    expect(root.textContent).toContain('ainda não está ligada');
  });

  it('never shows the text of an unknown error', async () => {
    const { root } = await render(new Error('SELECT * FROM payments'));
    expect(root.textContent).not.toContain('SELECT');
    expect(root.textContent).toContain('erro inesperado');
  });
});
