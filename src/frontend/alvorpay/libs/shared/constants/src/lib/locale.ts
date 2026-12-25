export const LANGUAGES = ['pt', 'en'] as const;
export type Language = (typeof LANGUAGES)[number];

export const DEFAULT_LANGUAGE: Language = 'pt';
export const DEFAULT_CURRENCY = 'MZN';

/** Merchants read reports in Mozambican time, wherever the browser is. */
export const BUSINESS_TIME_ZONE = 'Africa/Maputo';

/** Browsers have no data for `en-MZ` and would fall back to American dates, so English uses `en-GB`. */
export const LOCALES: Readonly<Record<Language, string>> = { pt: 'pt-MZ', en: 'en-GB' };
