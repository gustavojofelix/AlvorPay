/**
 * A Mozambican mobile number as the API expects it, such as 258841234567, or null.
 * People write it with or without the country code, and with spaces.
 */
export function toPhoneNumber(text: string): string | null {
  const digits = text.replace(/[\s().-]/g, '').replace(/^(\+|00)/, '');
  const number = digits.length === 9 ? `258${digits}` : digits;
  return /^2588[2-7]\d{7}$/.test(number) ? number : null;
}
