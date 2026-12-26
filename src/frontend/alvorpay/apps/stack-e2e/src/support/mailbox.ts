import { expect } from '@playwright/test';
import { ADDRESSES } from './addresses';

interface Search {
  readonly messages: readonly { readonly ID: string }[];
}

/** The newest link to a path that was sent to an address, waiting until the worker sends it. */
export async function linkFor(email: string, path: string): Promise<URL> {
  let link: string | undefined;
  await expect
    .poll(
      async () => {
        const query = encodeURIComponent(`to:"${email}"`);
        const found = await fetch(`${ADDRESSES.mail}/api/v1/search?query=${query}`);
        for (const { ID } of ((await found.json()) as Search).messages) {
          const message = await fetch(`${ADDRESSES.mail}/api/v1/message/${ID}`);
          const { Text } = (await message.json()) as { Text: string };
          link ??= Text.match(new RegExp(`https?://\\S+${path}\\?\\S+`))?.[0];
        }
        return link;
      },
      { message: `an email to ${email} with ${path}`, timeout: 60_000 },
    )
    .toBeDefined();
  return new URL(link as string);
}
