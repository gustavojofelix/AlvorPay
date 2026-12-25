import { TestBed } from '@angular/core/testing';
import { ConfirmDialog } from './confirm-dialog';

describe('ConfirmDialog', () => {
  beforeEach(() => {
    // jsdom has no modal dialogs. The browser tests cover focus and Escape.
    HTMLDialogElement.prototype.showModal = function (this: HTMLDialogElement) {
      this.open = true;
    };
    HTMLDialogElement.prototype.close = function (this: HTMLDialogElement) {
      this.open = false;
      this.dispatchEvent(new Event('close'));
    };
  });

  it('acts only when confirmed, and stays open until the caller closes it', async () => {
    const fixture = TestBed.createComponent(ConfirmDialog);
    fixture.componentRef.setInput('heading', 'Revogar?');
    fixture.componentRef.setInput('confirmLabel', 'Revogar chave');
    fixture.componentRef.setInput('open', true);
    const confirmed = vi.fn();
    fixture.componentInstance.confirmed.subscribe(confirmed);
    await fixture.whenStable();
    const dialog: HTMLDialogElement = fixture.nativeElement.querySelector('dialog');
    const button = (text: string) =>
      Array.from(dialog.querySelectorAll('button')).find((candidate) =>
        candidate.textContent?.includes(text),
      );
    expect(dialog.open).toBe(true);

    button('Revogar chave')?.click();
    expect(confirmed).toHaveBeenCalledTimes(1);
    expect(dialog.open).toBe(true);

    button('Cancelar')?.click();
    await fixture.whenStable();
    expect(dialog.open).toBe(false);
    expect(confirmed).toHaveBeenCalledTimes(1);
  });
});
