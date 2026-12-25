import { expect, test } from '@playwright/test';
import { openMenu, signIn } from './sign-in';

test('returns to the requested page after signing in, and ends the session', async ({ page }) => {
  await page.goto('/webhooks');
  await expect(page).toHaveURL(/\/login\?returnUrl=%2Fwebhooks$/);
  await page.getByLabel('Email', { exact: true }).fill('ana@exemplo.co.mz');
  await page.getByLabel('Palavra-passe', { exact: true }).fill('qualquer-uma');
  await page.getByRole('button', { name: 'Iniciar sessão' }).click();
  await expect(page.getByRole('heading', { level: 1, name: 'Webhooks' })).toBeVisible();

  await page.getByRole('button', { name: /^Conta de/ }).click();
  await page.getByRole('menuitem', { name: 'Terminar sessão' }).click();
  await expect(page).toHaveURL(/\/login$/);
  await page.goto('/dashboard');
  await expect(page).toHaveURL(/\/login/);
});

test('shows meticais, and says that the data is invented', async ({ page }) => {
  await signIn(page);
  await expect(page.getByText('os dados são fictícios')).toBeVisible();
  await expect(page.getByText(/^\s*[\d\s]+,\d{2}\sMZN\s*$/).first()).toBeVisible();
  await expect(page.getByRole('table', { name: 'Pagamentos recentes' })).toBeVisible();
});

test('changes the language and theme, and remembers both', async ({ page }) => {
  await signIn(page);
  await page.getByRole('button', { name: /^Idioma/ }).click();
  await page.getByRole('menuitemradio', { name: 'English' }).click();
  await page.getByRole('button', { name: 'Theme' }).click();
  await page.getByRole('menuitemradio', { name: 'Dark' }).click();
  await page.reload();
  await expect(page.getByRole('heading', { level: 1, name: 'Dashboard' })).toBeVisible();
  await expect(page.locator('html')).toHaveAttribute('data-theme', 'dark');
  await expect(page.locator('html')).toHaveAttribute('lang', 'en-GB');
});

test('changes the period with chosen dates', async ({ page }) => {
  await signIn(page);
  const period = page.getByRole('combobox', { name: 'Período' });
  await period.selectOption({ label: 'Escolher datas…' });
  const dialog = page.getByRole('dialog', { name: 'Escolher período' });
  await dialog.getByLabel('De', { exact: true }).fill('2026-01-05');
  await dialog.getByLabel('Até', { exact: true }).fill('2026-01-01');
  await dialog.getByRole('button', { name: 'Aplicar' }).click();
  await expect(dialog.getByText('igual ou posterior')).toBeVisible();
  await dialog.getByLabel('Até', { exact: true }).fill('2026-01-20');
  await dialog.getByRole('button', { name: 'Aplicar' }).click();
  await expect(dialog).toBeHidden();
  await expect(page.getByText(/16 dias anteriores/)).toBeVisible();
});

test('never scrolls sideways, and reaches every page', async ({ page, isMobile }) => {
  await signIn(page);
  const overflow = () =>
    page.evaluate(
      () => document.documentElement.scrollWidth - document.documentElement.clientWidth,
    );
  expect(await overflow()).toBe(0);
  await openMenu(page, isMobile);
  await page.getByRole('link', { name: 'Definições' }).click();
  await expect(page.getByRole('heading', { level: 1, name: 'Definições' })).toBeVisible();
  await expect(page.getByRole('link', { name: 'Definições' })).toBeVisible({ visible: !isMobile });
  await page.goto('/design-system');
  await expect(page.getByRole('heading', { level: 1 })).toBeVisible();
  expect(await overflow()).toBe(0);
});

test('a dialog keeps the focus and gives it back', async ({ page }) => {
  await page.goto('/design-system');
  const opener = page.getByRole('button', { name: 'Revogar chave' });
  await opener.click();
  const dialog = page.getByRole('dialog', { name: 'Revogar esta chave?' });
  await expect(dialog).toBeVisible();
  await page.keyboard.press('Escape');
  await expect(dialog).toBeHidden();
  await expect(opener).toBeFocused();
});

test('pages through transactions, and returns to the same page', async ({ page, isMobile }) => {
  await signIn(page);
  await openMenu(page, isMobile);
  await page.getByRole('link', { name: 'Transações' }).click();
  const table = page.getByRole('table', { name: 'Transações' });
  const links = table.getByRole('link');
  await expect(links).toHaveCount(20);
  const newest = await links.first().getAttribute('href');

  await page.getByRole('button', { name: 'Página seguinte' }).click();
  await expect(page.getByText('Página 2 · 20 pagamentos')).toBeVisible();
  await expect(links.first()).not.toHaveAttribute('href', newest ?? '');
  const reference = (await links.first().textContent())?.trim() ?? '';
  await links.first().click();
  await expect(page.getByRole('heading', { level: 1, name: reference })).toBeVisible();
  await page.reload();
  await expect(page.getByRole('heading', { level: 1, name: reference })).toBeVisible();

  await page.goBack();
  await expect(page.getByText('Página 2 · 20 pagamentos')).toBeVisible();
  await page.getByRole('button', { name: 'Página anterior' }).click();
  await expect(links.first()).toHaveAttribute('href', newest ?? '');
});

test('finds a payment by its reference', async ({ page }) => {
  await signIn(page);
  await page.goto('/transactions');
  const links = page.getByRole('table', { name: 'Transações' }).getByRole('link');
  const reference = (await links.first().textContent())?.trim() ?? '';
  const search = page.getByRole('searchbox', { name: 'Referência completa' });
  await search.fill(reference);
  await search.press('Enter');
  await expect(page.getByText(`Pagamentos com a referência ${reference}`)).toBeVisible();
  await expect(links.first()).toHaveText(reference);

  await search.fill('NAO-EXISTE');
  await search.press('Enter');
  await expect(page.getByText('Nenhum pagamento com esta referência')).toBeVisible();
  await page.getByRole('link', { name: 'Limpar pesquisa' }).click();
  await expect(links).toHaveCount(20);
});

test('changes the preferences in the settings, and remembers them', async ({ page }) => {
  await signIn(page);
  await page.goto('/settings');
  await page.getByRole('radio', { name: 'English' }).check();
  await page.getByRole('radio', { name: 'Dark' }).check();
  await page.reload();
  await expect(page.getByRole('heading', { level: 1, name: 'Settings' })).toBeVisible();
  await expect(page.getByRole('radio', { name: 'Dark' })).toBeChecked();
  await expect(page.locator('html')).toHaveAttribute('data-theme', 'dark');
});
