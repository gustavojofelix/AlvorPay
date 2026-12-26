/** When a day begins in Mozambique, which keeps the same time (UTC+2) all year. */
export function startOfDay(day: string): string {
  return new Date(`${day}T00:00:00+02:00`).toISOString();
}
