import { Component } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
import { of } from 'rxjs';
import { AuthenticationGateway } from './authentication-gateway';
import { signedInGuard, signedOutGuard } from './guards';
import { Session } from './session';

@Component({ template: '' })
class Page {}

const SESSION: Session = {
  user: { id: 'u', name: 'Ana', email: 'a@b.mz', isEmailVerified: true },
  staff: null,
  merchants: [],
};

describe('guards', () => {
  async function open(url: string, session: Session | null): Promise<string> {
    TestBed.configureTestingModule({
      providers: [
        { provide: AuthenticationGateway, useValue: { restore: () => of(session) } },
        provideRouter([
          { path: 'login', component: Page, canActivate: [signedOutGuard] },
          { path: 'dashboard', component: Page, canActivate: [signedInGuard] },
          { path: '', pathMatch: 'full', component: Page, canActivate: [signedInGuard] },
        ]),
      ],
    });
    await RouterTestingHarness.create(url);
    return TestBed.inject(Router).url;
  }

  it('sends a visitor to sign in, and remembers where they were going', async () => {
    expect(await open('/dashboard?a=1', null)).toBe('/login?returnUrl=%2Fdashboard%3Fa%3D1');
  });

  it('lets a signed-in user through', async () => {
    expect(await open('/dashboard', SESSION)).toBe('/dashboard');
  });

  it('keeps a signed-in user off the sign-in page', async () => {
    expect(await open('/login', SESSION)).toBe('/');
  });
});
