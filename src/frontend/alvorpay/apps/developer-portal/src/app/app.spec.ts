import { TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
import { appConfig } from './app.config';
import { NAVIGATION } from './developer-shell/navigation';

describe('developer portal routes', () => {
  beforeEach(() => {
    localStorage.clear();
    sessionStorage.clear();
    TestBed.configureTestingModule({ providers: appConfig.providers });
  });

  const [documentation, ...tools] = NAVIGATION.map(({ items }) => items.map(({ link }) => link));

  it.each([...documentation, '/nowhere'])('opens %s to everyone', async (link) => {
    const harness = await RouterTestingHarness.create(link);
    await harness.fixture.whenStable();
    expect(TestBed.inject(Router).url).toBe(link);
    expect(harness.fixture.nativeElement.querySelector('a[href="/login"]')).not.toBeNull();
  });

  it.each([...tools.flat(), '/logs/1', '/sandbox/transactions/1', '/webhooks/deliveries/1'])(
    'protects %s',
    async (link) => {
      await RouterTestingHarness.create(link);
      expect(TestBed.inject(Router).url).toBe(`/login?returnUrl=${encodeURIComponent(link)}`);
    },
  );

  it.each(tools.flat())('has a page behind the menu item %s', async (link) => {
    sessionStorage.setItem('alvorpay.demo-signed-in', 'true');
    const harness = await RouterTestingHarness.create(link);
    await harness.fixture.whenStable();
    const root = harness.fixture.nativeElement as HTMLElement;
    expect(TestBed.inject(Router).url).toBe(link);
    expect(root.querySelector('h1')?.textContent?.trim()).toBeTruthy();
    expect(root.textContent).not.toContain('Página não encontrada');
    expect(root.querySelectorAll('nav [aria-current=page]')).toHaveLength(1);
  });
});
