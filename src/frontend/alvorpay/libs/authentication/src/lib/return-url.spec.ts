import { safeReturnUrl } from './return-url';

describe('safeReturnUrl', () => {
  it('keeps an address inside the portal', () => {
    expect(safeReturnUrl('/transactions?limit=20')).toBe('/transactions?limit=20');
  });

  it.each([undefined, null, '', 'https://example.com', '//example.com', '/\\example.com'])(
    'replaces %s',
    (url) => {
      expect(safeReturnUrl(url)).toBe('/');
    },
  );
});
