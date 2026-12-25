import { TestBed } from '@angular/core/testing';
import { STORAGE_KEYS } from '@alvorpay/shared/constants';
import { Theme } from './theme';

describe('Theme', () => {
  beforeEach(() => localStorage.clear());

  it('applies and remembers a choice', () => {
    const theme = TestBed.inject(Theme);
    theme.choose('dark');
    TestBed.tick();
    expect(document.documentElement.dataset['theme']).toBe('dark');
    expect(localStorage.getItem(STORAGE_KEYS.theme)).toBe('dark');
  });

  it('restores the stored choice', () => {
    localStorage.setItem(STORAGE_KEYS.theme, 'light');
    expect(TestBed.inject(Theme).active()).toBe('light');
  });

  it('follows the system until someone chooses', () => {
    expect(TestBed.inject(Theme).preference()).toBe('system');
  });
});
