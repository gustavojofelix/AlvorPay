import { Provider } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { Routes, provideRouter, withComponentInputBinding } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
import { of } from 'rxjs';
import { AuthenticationGateway, SessionStore } from '@alvorpay/authentication';
import { ApplicationsGateway } from './lib/applications-gateway';

// Only tests import this file.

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
              { id: 'a1', merchantId: 'a', name: 'Loja online' },
              { id: 'a2', merchantId: 'a', name: 'Outra' },
            ]),
        },
      },
      {
        provide: AuthenticationGateway,
        useValue: {
          signIn: () =>
            of({
              user: { id: 'u', name: 'Ana', email: 'a@b.mz' },
              merchants: [{ id: 'a', name: 'A', status: 'ACTIVE' }],
            }),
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
