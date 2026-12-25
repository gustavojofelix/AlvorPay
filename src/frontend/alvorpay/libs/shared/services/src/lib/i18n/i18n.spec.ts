import { TestBed } from '@angular/core/testing';
import { STORAGE_KEYS } from '@alvorpay/shared/constants';
import { Formatter } from '../formatter';
import { I18n } from './i18n';
import { defineTranslations } from './translations';

const TEXTS = defineTranslations({
  pt: { hello: 'Olá', items: (count: number) => `${count} itens` },
  en: { hello: 'Hello', items: (count) => `${count} items` },
});

describe('I18n', () => {
  beforeEach(() => localStorage.clear());

  it('starts in Portuguese (Mozambique)', () => {
    const i18n = TestBed.inject(I18n);
    TestBed.tick();
    expect(i18n.locale()).toBe('pt-MZ');
    expect(document.documentElement.lang).toBe('pt-MZ');
  });

  it('changes texts and formats together, and remembers the choice', () => {
    const i18n = TestBed.inject(I18n);
    const format = TestBed.inject(Formatter);
    const texts = i18n.texts(TEXTS);
    expect(texts().items(3)).toBe('3 itens');
    expect(format.percent(0.5)).toBe('50%');
    expect(format.money({ amount: 1050, currency: 'MZN' })).toContain('10,50');

    i18n.choose('en');

    expect(texts().hello).toBe('Hello');
    expect(format.money({ amount: 1050, currency: 'MZN' })).toContain('10.50');
    expect(localStorage.getItem(STORAGE_KEYS.language)).toBe('en');
  });

  it('ignores an unknown stored language', () => {
    localStorage.setItem(STORAGE_KEYS.language, 'xx');
    expect(TestBed.inject(I18n).language()).toBe('pt');
  });
});
