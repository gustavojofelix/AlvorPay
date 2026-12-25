import { isAcceptableAddress } from './webhook-address';

describe('isAcceptableAddress', () => {
  it.each(['https://loja.example/webhooks', 'https://api.loja.example:8443/a?b=c'])(
    'accepts %s',
    (address) => expect(isAcceptableAddress(address)).toBe(true),
  );

  it.each([
    '',
    'loja.example',
    'http://loja.example',
    'https://localhost/webhooks',
    'https://127.0.0.1/',
    'https://[::1]/',
    'https://ana:segredo@loja.example/',
    'https://loja.example/#parte',
    `https://loja.example/${'a'.repeat(500)}`,
  ])('refuses %s', (address) => expect(isAcceptableAddress(address)).toBe(false));
});
