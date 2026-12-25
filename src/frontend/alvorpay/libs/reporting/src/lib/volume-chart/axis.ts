/** Round values from zero to at least `maximum`, for the lines of a chart. */
export function axisTicks(maximum: number, steps = 4): number[] {
  if (maximum <= 0) {
    return [0];
  }
  const rough = maximum / steps;
  const magnitude = 10 ** Math.floor(Math.log10(rough));
  const step = [1, 2, 2.5, 5, 10].map((factor) => factor * magnitude).find((s) => s >= rough);
  const size = step ?? 10 * magnitude;
  return Array.from({ length: Math.ceil(maximum / size) + 1 }, (_, index) => index * size);
}

/** The positions of at most `limit` labels, spread evenly and starting with the first. */
export function labelledIndexes(count: number, limit: number): number[] {
  const step = Math.max(1, Math.ceil(count / Math.max(1, limit)));
  return Array.from({ length: Math.ceil(count / step) }, (_, index) => index * step);
}
