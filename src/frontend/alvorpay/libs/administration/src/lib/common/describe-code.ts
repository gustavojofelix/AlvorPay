/** The backend can add codes, so an unknown one is shown as it was recorded. */
export function describeCode(code: string, names: Readonly<Record<string, string>>): string {
  return Object.hasOwn(names, code) ? names[code] : code;
}
