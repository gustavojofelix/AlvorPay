import { Page } from '@playwright/test';

export interface Answer {
  readonly status: number;
  readonly body: unknown;
}

/** Calls the API with the session of a page, as a script in the browser console could. */
export function callApi(
  page: Page,
  method: string,
  path: string,
  body?: object,
  headers: Record<string, string> = {},
): Promise<Answer> {
  return page.evaluate(
    async ([method, path, body, headers]) => {
      const token = document.cookie.match(/(?:^|; )XSRF-TOKEN=([^;]+)/)?.[1] ?? '';
      const response = await fetch(`/api/v1${path}`, {
        method,
        headers: {
          'X-XSRF-TOKEN': decodeURIComponent(token),
          ...(body ? { 'Content-Type': 'application/json' } : {}),
          ...headers,
        },
        body: body ? JSON.stringify(body) : undefined,
      });
      const text = await response.text();
      return { status: response.status, body: text ? (JSON.parse(text) as unknown) : null };
    },
    [method, path, body, headers] as const,
  );
}
