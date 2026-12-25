import { initials } from './initials';

describe('initials', () => {
  it.each([
    ['Ana Bela Macuácua', 'AM'],
    ['érica', 'É'],
    ['  ', ''],
  ])('shortens "%s" to "%s"', (name, expected) => {
    expect(initials(name)).toBe(expected);
  });
});
