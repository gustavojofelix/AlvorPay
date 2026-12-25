import { TestBed } from '@angular/core/testing';
import { RouterTestingHarness } from '@angular/router/testing';
import { appConfig } from './app.config';

describe('developer-portal', () => {
  it('says that it is still in development', async () => {
    localStorage.clear();
    TestBed.configureTestingModule({ providers: appConfig.providers });
    const harness = await RouterTestingHarness.create('/');
    expect(harness.routeNativeElement?.textContent).toContain('Portal do programador');
    expect(harness.routeNativeElement?.textContent).toContain('Ainda em desenvolvimento');
  });
});
