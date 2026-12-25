import { Injectable, signal } from '@angular/core';
import { Tone } from '../tone';

export interface Toast {
  readonly id: number;
  readonly tone: Tone;
  readonly message: string;
}

const VISIBLE_FOR_MILLISECONDS = 6000;

/** Short confirmations. Errors that need action belong in the page, because these disappear. */
@Injectable({ providedIn: 'root' })
export class Toaster {
  private readonly shown = signal<readonly Toast[]>([]);
  private nextId = 0;
  readonly toasts = this.shown.asReadonly();

  show(message: string, tone: Tone = 'success'): void {
    const id = this.nextId++;
    this.shown.update((toasts) => [...toasts, { id, tone, message }]);
    setTimeout(() => this.dismiss(id), VISIBLE_FOR_MILLISECONDS);
  }

  dismiss(id: number): void {
    this.shown.update((toasts) => toasts.filter((toast) => toast.id !== id));
  }
}
