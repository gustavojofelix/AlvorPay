import { ComponentFixture, TestBed } from '@angular/core/testing';
import { AppShell } from './app-shell';

describe('AppShell', () => {
  let fixture: ComponentFixture<AppShell>;
  let shell: HTMLElement;

  beforeEach(async () => {
    fixture = TestBed.createComponent(AppShell);
    fixture.componentRef.setInput('skipLabel', 'Ir para o conteúdo');
    fixture.componentRef.setInput('closeLabel', 'Fechar');
    shell = fixture.nativeElement;
    document.body.appendChild(shell);
    await fixture.whenStable();
  });

  it('lets keyboard users skip the menu', () => {
    shell.querySelector<HTMLElement>('.skip')?.click();
    expect(document.activeElement).toBe(shell.querySelector('main'));
  });

  it('moves focus into the drawer, blocks the page behind it, and closes on Escape', async () => {
    fixture.componentInstance.drawerOpen.set(true);
    await fixture.whenStable();
    const page = shell.querySelector('.page') as HTMLElement & { inert: boolean };
    expect(document.activeElement).toBe(shell.querySelector('.sidebar'));
    expect(page.inert).toBe(true);

    document.dispatchEvent(new KeyboardEvent('keydown', { key: 'Escape' }));
    await fixture.whenStable();
    expect(page.inert).toBe(false);
    expect(fixture.componentInstance.drawerOpen()).toBe(false);
  });
});
