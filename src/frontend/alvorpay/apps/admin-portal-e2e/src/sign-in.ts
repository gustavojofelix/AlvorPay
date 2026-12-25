import { Page, expect } from '@playwright/test';

/** Opens a page that needs a session, signing in on the way. */
export async function openSignedIn(page: Page, path: string, heading: string): Promise<void> {
  await page.goto(path);
  await page.getByLabel('Email', { exact: true }).fill('ana@exemplo.co.mz');
  await page.getByLabel('Palavra-passe', { exact: true }).fill('qualquer-uma');
  await page.getByRole('button', { name: 'Iniciar sessão' }).click();
  await expect(page.getByRole('heading', { level: 1, name: heading, exact: true })).toBeVisible();
}
