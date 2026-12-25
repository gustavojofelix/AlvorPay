import { Page, expect } from '@playwright/test';

export async function signIn(page: Page): Promise<void> {
  await page.goto('/login');
  await page.getByLabel('Email', { exact: true }).fill('ana@exemplo.co.mz');
  await page.getByLabel('Palavra-passe', { exact: true }).fill('qualquer-uma');
  await page.getByRole('button', { name: 'Iniciar sessão' }).click();
  await expect(page.getByRole('heading', { level: 1, name: 'Painel' })).toBeVisible();
}

/** On a phone the menu is a drawer. On a desktop it is always there. */
export async function openMenu(page: Page, isMobile: boolean): Promise<void> {
  if (isMobile) {
    await page.getByRole('button', { name: 'Abrir menu' }).click();
  }
}
