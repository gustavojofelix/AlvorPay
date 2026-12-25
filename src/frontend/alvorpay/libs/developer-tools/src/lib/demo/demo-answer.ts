import { InjectionToken, inject } from '@angular/core';
import { Observable, defer, delay, of } from 'rxjs';

/** How long each demo answer takes, to make loading states visible. Zero in tests. */
export const DEMO_TOOLS_DELAY = new InjectionToken<number>('DEMO_TOOLS_DELAY');

export type DemoAnswer = <T>(create: () => T) => Observable<T>;

export function injectDemoAnswer(): DemoAnswer {
  const wait = inject(DEMO_TOOLS_DELAY);
  return (create) => {
    const answer = defer(() => of(create()));
    return wait > 0 ? answer.pipe(delay(wait)) : answer;
  };
}
