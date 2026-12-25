import { Language } from '@alvorpay/shared/constants';

/** Keeps the shape of a text while accepting any wording. */
type Wording<T> = T extends string
  ? string
  : T extends (...args: infer Args) => string
    ? (...args: Args) => string
    : { readonly [Key in keyof T]: Wording<T[Key]> };

export type Translations<T> = Readonly<Record<Language, T>>;

/**
 * Declares the texts of one feature. Portuguese defines the keys, and leaving one out of
 * another language is a compile error. Use a function for a text with values in it.
 */
export function defineTranslations<const T>(texts: {
  readonly pt: T;
  readonly en: Wording<NoInfer<T>>;
}): Translations<Wording<T>> {
  return texts as Translations<Wording<T>>;
}
