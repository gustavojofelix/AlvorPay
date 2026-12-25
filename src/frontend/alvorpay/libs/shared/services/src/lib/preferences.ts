import { Injectable } from '@angular/core';

/** Remembers preferences in the browser. Works without storage too, which some privacy modes block. */
@Injectable({ providedIn: 'root' })
export class Preferences {
  read<T extends string>(key: string, allowed: readonly T[]): T | null {
    try {
      const value = localStorage.getItem(key);
      return allowed.find((candidate) => candidate === value) ?? null;
    } catch {
      return null;
    }
  }

  write(key: string, value: string): void {
    try {
      localStorage.setItem(key, value);
    } catch {
      // The choice then lasts until the page is closed.
    }
  }
}
