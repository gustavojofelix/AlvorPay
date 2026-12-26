import { Page, expect } from '@playwright/test';
import { linkFor } from './mailbox';
import { oneTimeCode } from './one-time-code';

export interface Person {
  readonly email: string;
  readonly password: string;
  /** Of the authenticator app. */
  readonly key: string;
}

const PASSWORD = 'uma frase longa só para testes';

/** Follows the invitation in the email, chooses a password and sets up the authenticator. */
export async function acceptInvitation(page: Page, email: string, portal: string): Promise<Person> {
  const link = await linkFor(email, '/accept-invitation');
  await page.goto(`${portal}${link.pathname}${link.search}`);
  await page.getByLabel('Nova palavra-passe').fill(PASSWORD);
  await page.getByRole('button', { name: 'Criar conta' }).click();
  await expect(page.getByText('Conta criada')).toBeVisible();

  await page.goto(`${portal}/login`);
  await enterPassword(page, email, PASSWORD);
  const shown = await page.getByRole('region', { name: 'Chave de configuração' }).textContent();
  const key = (shown ?? '').trim();
  await page.getByLabel('Código', { exact: true }).fill(await oneTimeCode(key));
  await page.getByRole('button', { name: 'Confirmar' }).click();
  await expect(page.getByRole('region', { name: 'Códigos' })).toBeVisible();
  await page.getByRole('button', { name: 'Já guardei os códigos' }).click();
  await expect(page).not.toHaveURL(/second-factor|login/);
  return { email, password: PASSWORD, key };
}

export async function signIn(page: Page, person: Person, portal: string): Promise<void> {
  await page.goto(`${portal}/login`);
  await enterPassword(page, person.email, person.password);
  await page.getByLabel('Código', { exact: true }).fill(await oneTimeCode(person.key));
  await page.getByRole('button', { name: 'Confirmar' }).click();
  await expect(page).not.toHaveURL(/second-factor|login/);
}

export async function enterPassword(page: Page, email: string, password: string): Promise<void> {
  await page.getByLabel('Email').fill(email);
  await page.getByLabel('Palavra-passe', { exact: true }).fill(password);
  await page.getByRole('button', { name: 'Iniciar sessão' }).click();
}
