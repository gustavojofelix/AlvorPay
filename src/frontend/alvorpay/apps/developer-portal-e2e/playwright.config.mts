import { defineConfig, devices } from '@playwright/test';
import { nxE2EPreset } from '@nx/playwright/preset';
import { workspaceRoot } from '@nx/devkit';

const baseURL = process.env['BASE_URL'] || 'http://localhost:4201';

/** Runs against the `testing` build, which has invented data that answers at once. */
export default defineConfig({
  ...nxE2EPreset(import.meta.dirname, { testDir: './src' }),
  use: {
    baseURL,
    locale: 'pt-MZ',
    // Set it to `chrome` or `msedge` to use an installed browser instead of downloading one.
    channel: process.env['PLAYWRIGHT_CHANNEL'],
    trace: 'on-first-retry',
  },
  webServer: {
    command: 'node tools/nx.mjs serve developer-portal --configuration=testing',
    url: baseURL,
    reuseExistingServer: !process.env['CI'],
    timeout: 180_000,
    cwd: workspaceRoot,
  },
  projects: [
    { name: 'desktop', use: { ...devices['Desktop Chrome'] } },
    { name: 'phone', use: { ...devices['Pixel 7'] } },
  ],
});
