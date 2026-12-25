/** Preferences only. Credentials and tokens never go into browser storage. */
export const STORAGE_KEYS = {
  language: 'alvorpay.language',
  /** Also read by theme-init.js before Angular starts. */
  theme: 'alvorpay.theme',
} as const;
