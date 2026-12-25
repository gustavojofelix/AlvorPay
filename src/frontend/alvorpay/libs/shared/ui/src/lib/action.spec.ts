import { signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { Subject, of, throwError } from 'rxjs';
import { ApiError } from '@alvorpay/shared/models';
import { Action } from './action';

describe('Action', () => {
  const owner = signal('a');
  let action: Action;

  beforeEach(() => {
    localStorage.clear();
    owner.set('a');
    action = TestBed.runInInjectionContext(() => new Action(owner));
  });

  it('gives the answer', async () => {
    expect(await action.run(of(5))).toEqual({ value: 5 });
    expect(action.busy()).toBe(false);
  });

  it('runs once at a time', async () => {
    const answer = new Subject<void>();
    const first = action.run(answer);
    expect(action.busy()).toBe(true);
    const second = vi.fn(() => of(1));
    expect(await action.run(second())).toBeNull();
    answer.next();
    expect(await first).toEqual({ value: undefined });
  });

  it('explains a failure until the next attempt', async () => {
    expect(await action.run(throwError(() => new ApiError('conflict')))).toBeNull();
    expect(action.error()).toContain('Os dados foram alterados');
    await action.run(of(1));
    expect(action.error()).toBeNull();
  });

  it('keeps neither an answer nor an error for another owner', async () => {
    await action.run(throwError(() => new ApiError('conflict')));
    owner.set('b');
    expect(action.error()).toBeNull();
    const answer = new Subject<number>();
    const running = action.run(answer);
    owner.set('c');
    answer.next(1);
    expect(await running).toBeNull();
  });
});
