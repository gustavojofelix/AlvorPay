import { TestBed } from '@angular/core/testing';
import { Theme } from '@alvorpay/shared/services';
import { PreferencesMenu } from './preferences-menu';

describe('PreferencesMenu', () => {
  it('changes the language and theme, and marks the choice', async () => {
    localStorage.clear();
    const fixture = TestBed.createComponent(PreferencesMenu);
    await fixture.whenStable();
    const root: HTMLElement = fixture.nativeElement;
    const item = (text: string) =>
      Array.from(root.querySelectorAll<HTMLElement>('[role=menuitemradio]')).find((candidate) =>
        candidate.textContent?.includes(text),
      );
    item('English')?.click();
    await fixture.whenStable();
    item('Dark')?.click();
    await fixture.whenStable();
    expect(item('English')?.getAttribute('aria-checked')).toBe('true');
    expect(item('Português')?.getAttribute('aria-checked')).toBe('false');
    expect(TestBed.inject(Theme).active()).toBe('dark');
  });
});
