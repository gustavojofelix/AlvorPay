import { axisTicks, labelledIndexes } from './axis';

describe('axisTicks', () => {
  it.each([
    [0, [0]],
    [100, [0, 25, 50, 75, 100]],
    [130, [0, 50, 100, 150]],
    [7_300_000, [0, 2_000_000, 4_000_000, 6_000_000, 8_000_000]],
  ])('covers %i with round values', (maximum, expected) => {
    expect(axisTicks(maximum)).toEqual(expected);
  });
});

describe('labelledIndexes', () => {
  it('never returns more than the limit', () => {
    expect(labelledIndexes(30, 6)).toEqual([0, 5, 10, 15, 20, 25]);
    expect(labelledIndexes(3, 6)).toEqual([0, 1, 2]);
    expect(labelledIndexes(366, 7).length).toBeLessThanOrEqual(7);
  });
});
