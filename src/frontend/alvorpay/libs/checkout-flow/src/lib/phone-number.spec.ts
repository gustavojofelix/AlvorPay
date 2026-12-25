import { toPhoneNumber } from './phone-number';

describe('toPhoneNumber', () => {
  it.each(['841234567', '84 123 4567', '+258 84 123 4567', '00258841234567', '258-84-123-4567'])(
    'reads %s',
    (text) => expect(toPhoneNumber(text)).toBe('258841234567'),
  );

  it.each([
    '',
    '84123456',
    '8412345678',
    '811234567',
    '+351 912 345 678',
    '84123456a',
    '21 123 456',
  ])('refuses "%s"', (text) => expect(toPhoneNumber(text)).toBeNull());
});
