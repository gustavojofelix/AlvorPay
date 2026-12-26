import { Provider } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { Routes, provideRouter, withComponentInputBinding } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
import { of } from 'rxjs';
import { AuthenticationGateway, SessionStore } from '@alvorpay/authentication';
import { sessionOf } from '@alvorpay/authentication/testing';
import { Application } from './lib/application';
import { ApplicationsGateway } from './lib/applications-gateway';

// Only tests import this file.

export function application(changes: Partial<Application> = {}): Application {
  return {
    id: 'a1',
    merchantId: 'a',
    name: 'Loja online',
    description: null,
    status: 'ACTIVE',
    paymentMethods: [],
    activeKeys: 1,
    createdAt: '2026-01-05T08:00:00Z',
    ...changes,
  };
}

/** Opens a page as someone with the applications `a1` and `a2`. */
export async function openPage(routes: Routes, url: string, providers: Provider[]) {
  localStorage.clear();
  imitateDialogs();
  TestBed.configureTestingModule({
    providers: [
      provideRouter(routes, withComponentInputBinding()),
      {
        provide: ApplicationsGateway,
        useValue: {
          list: () =>
            of([
              application({ id: 'a1', name: 'Loja online' }),
              application({ id: 'a2', name: 'Outra' }),
            ]),
        },
      },
      {
        provide: AuthenticationGateway,
        useValue: {
          signIn: () => of(sessionOf()),
        },
      },
      ...providers,
    ],
  });
  await TestBed.inject(SessionStore).signIn({ email: '', password: '' });
  const harness = await RouterTestingHarness.create(url);
  const settle = async () => {
    // An action finishes after its answer, so let the promises run before looking.
    await new Promise((resolve) => setTimeout(resolve));
    await harness.fixture.whenStable();
  };
  await settle();
  const page = harness.routeNativeElement as HTMLElement;
  const find = <T extends HTMLElement>(selector: string, name: string) =>
    Array.from(page.querySelectorAll<T>(selector)).find((element) =>
      `${element.getAttribute('aria-label') ?? ''} ${element.textContent}`.includes(name),
    );
  return {
    page,
    settle,
    text: () => page.textContent?.replace(/\s+/g, ' ') ?? '',
    button: (name: string) => find<HTMLButtonElement>('button', name),
    link: (name: string) => find<HTMLAnchorElement>('a', name),
    async click(name: string): Promise<void> {
      const button = find<HTMLButtonElement>('button', name);
      if (!button) {
        throw new Error(`There is no button "${name}".`);
      }
      button.click();
      await settle();
    },
    async type(label: string, value: string): Promise<void> {
      const id = find<HTMLLabelElement>('label', label)?.htmlFor;
      const control = page.querySelector<HTMLInputElement | HTMLSelectElement>(`[id="${id}"]`);
      if (!control) {
        throw new Error(`There is no field "${label}".`);
      }
      control.value = value;
      control.dispatchEvent(new Event(control.tagName === 'SELECT' ? 'change' : 'input'));
      control.dispatchEvent(new Event('blur'));
      await settle();
    },
  };
}

/** The browser imitation of the unit tests has no modal dialogs. */
function imitateDialogs(): void {
  HTMLDialogElement.prototype.showModal ??= function (this: HTMLDialogElement) {
    this.open = true;
  };
  HTMLDialogElement.prototype.close ??= function (this: HTMLDialogElement) {
    this.open = false;
    this.dispatchEvent(new Event('close'));
  };
}
