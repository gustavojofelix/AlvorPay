import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { APP_CONFIG } from '../app-config.token';

/** Values without content are left out of the address. */
export type ApiQuery = object;

/** Sends requests to the AlvorPay API. Paths start after `/api/v1`. */
@Injectable({ providedIn: 'root' })
export class Api {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = inject(APP_CONFIG).apiBaseUrl;

  get<T>(path: string, query: ApiQuery = {}): Observable<T> {
    return this.http.get<T>(this.url(path), { params: toParams(query) });
  }

  /** Repeating a request with the same key cannot create a second payment or refund. */
  post<T = void>(path: string, body: object = {}, idempotencyKey?: string): Observable<T> {
    return this.http.post<T>(this.url(path), body, {
      headers: idempotencyKey ? { 'Idempotency-Key': idempotencyKey } : {},
    });
  }

  put<T = void>(path: string, body: object): Observable<T> {
    return this.http.put<T>(this.url(path), body);
  }

  delete(path: string): Observable<void> {
    return this.http.delete<void>(this.url(path));
  }

  url(path: string): string {
    return this.baseUrl + path;
  }
}

function toParams(query: ApiQuery): Record<string, string | number | boolean> {
  return Object.fromEntries(
    Object.entries(query).filter(
      ([, value]) => value !== undefined && value !== null && value !== '',
    ),
  );
}
