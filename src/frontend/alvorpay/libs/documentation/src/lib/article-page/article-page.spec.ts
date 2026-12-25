import { TestBed } from '@angular/core/testing';
import { provideRouter, withComponentInputBinding } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
import { I18n } from '@alvorpay/shared/services';
import { DOCUMENTATION_ROUTES } from '../documentation.routes';

describe('ArticlePage', () => {
  async function open(url: string) {
    localStorage.clear();
    TestBed.configureTestingModule({
      providers: [provideRouter(DOCUMENTATION_ROUTES, withComponentInputBinding())],
    });
    const harness = await RouterTestingHarness.create(url);
    await harness.fixture.whenStable();
    return { harness, page: harness.routeNativeElement as HTMLElement };
  }

  it('links to its sections and to the pages around it', async () => {
    const { page } = await open('/docs/quickstart');
    const links = Array.from(page.querySelectorAll('.contents a, .around a'));
    const addresses = links.map((link) => link.getAttribute('href'));
    expect(addresses).toContain('/docs/quickstart#create');
    expect(page.querySelector('h2#create')).not.toBeNull();
    expect(addresses.slice(0, 2)).toEqual(['/docs', '/docs/authentication']);
  });

  it('keeps text, code and links apart, without extra spaces', async () => {
    const { page } = await open('/docs/quickstart');
    expect(page.textContent).toContain('com o id da resposta até o estado ser SUCCEEDED, FAILED,');
    expect(page.textContent).toContain('use webhooks em vez de');
    expect(page.querySelector('p a[href="/docs/webhooks"]')).not.toBeNull();
  });

  it('changes the language of every example together', async () => {
    const { harness, page } = await open('/docs/quickstart');
    const tab = Array.from(page.querySelectorAll<HTMLElement>('[role=tab]')).find(
      (candidate) => candidate.textContent?.trim() === 'C#',
    );
    tab?.click();
    await harness.fixture.whenStable();
    expect(page.textContent).not.toContain('curl "$ALVORPAY_URL');
    expect(page.querySelectorAll('[aria-selected=true]')).toHaveLength(3);
  });

  it('follows a change of language', async () => {
    const { harness, page } = await open('/docs');
    TestBed.inject(I18n).choose('en');
    await harness.fixture.whenStable();
    expect(page.querySelector('h1')?.textContent).toBe('Documentation');
  });
});
