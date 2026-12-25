import { TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
import { appConfig } from './app.config';
import { NAVIGATION } from './admin-shell/navigation';

describe('admin portal routes', () => {
  beforeEach(() => {
    localStorage.clear();
    sessionStorage.clear();
    vi.stubGlobal(
      'ResizeObserver',
      class {
        observe = vi.fn();
        disconnect = vi.fn();
      },
    );
    TestBed.configureTestingModule({ providers: appConfig.providers });
  });

  const links = NAVIGATION.flatMap((section) => section.items.map((item) => item.link));

  it.each([...links, '/transactions/1', '/merchants/1', '/nowhere'])(
    'protects %s',
    async (link) => {
      await RouterTestingHarness.create(link);
      expect(TestBed.inject(Router).url).toBe(`/login?returnUrl=${encodeURIComponent(link)}`);
    },
  );

  it.each(links)('has a page behind the menu item %s', async (link) => {
    sessionStorage.setItem('alvorpay.demo-signed-in', 'true');
    const harness = await RouterTestingHarness.create(link);
    await harness.fixture.whenStable();
    const page = harness.routeNativeElement as HTMLElement;
    expect(TestBed.inject(Router).url).toBe(link);
    expect(page.querySelector('h1')?.textContent?.trim()).toBeTruthy();
    expect(page.textContent).not.toContain('Página não encontrada');
  });

  it('has no page to register alone', async () => {
    await RouterTestingHarness.create('/register');
    expect(TestBed.inject(Router).url).toBe('/login?returnUrl=%2Fregister');
  });
});
