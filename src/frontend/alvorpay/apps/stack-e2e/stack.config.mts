import { defineConfig, devices } from '@playwright/test';

/**
 * Tests the four applications with the real API, worker, database and broker. Start those first; the
 * README of this folder says how. The other E2E projects need no backend, so `npm run e2e` leaves
 * this one out: Nx looks for files named `playwright.config`.
 */
export default defineConfig({
  testDir: './src',
  outputDir: '../../dist/.playwright/apps/stack-e2e/test-output',
  // The scenarios follow one payment through every application, so their order matters.
  workers: 1,
  fullyParallel: false,
  retries: 0,
  forbidOnly: !!process.env['CI'],
  timeout: 90_000,
  // The worker looks for due work every few seconds.
  expect: { timeout: 30_000 },
  reporter: [['list']],
  use: {
    ...devices['Desktop Chrome'],
    locale: 'pt-MZ',
    channel: process.env['PLAYWRIGHT_CHANNEL'],
    trace: 'retain-on-failure',
  },
  projects: [
    { name: 'people', testMatch: 'people.setup.ts' },
    { name: 'stack', testMatch: '*.spec.ts', dependencies: ['people'] },
  ],
});
