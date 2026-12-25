import { Injectable, computed, inject, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { AuthenticationGateway, Credentials } from './authentication-gateway';
import { Session } from './session';

/** The signed-in user and the merchant they are working with. Kept in memory only. */
@Injectable({ providedIn: 'root' })
export class SessionStore {
  private readonly gateway = inject(AuthenticationGateway);
  private readonly current = signal<Session | null>(null);
  private readonly chosenMerchantId = signal<string | null>(null);
  private restoring: Promise<void> | null = null;

  readonly user = computed(() => this.current()?.user ?? null);
  readonly merchants = computed(() => this.current()?.merchants ?? []);
  readonly merchant = computed(
    () =>
      this.merchants().find((merchant) => merchant.id === this.chosenMerchantId()) ??
      this.merchants()[0] ??
      null,
  );
  readonly signedIn = computed(() => this.current() !== null);

  /** Asks the server once whether a session exists. Without an answer, nobody is signed in. */
  restore(): Promise<void> {
    this.restoring ??= firstValueFrom(this.gateway.restore()).then(
      (session) => this.current.set(session),
      () => this.current.set(null),
    );
    return this.restoring;
  }

  async signIn(credentials: Credentials): Promise<void> {
    this.current.set(await firstValueFrom(this.gateway.signIn(credentials)));
  }

  /** Fails if the server did not end the session. Hiding that would leave a shared computer open. */
  async signOut(): Promise<void> {
    await firstValueFrom(this.gateway.signOut(), { defaultValue: undefined });
    this.clear();
  }

  /** The server no longer accepts the session. */
  clear(): void {
    this.current.set(null);
    this.chosenMerchantId.set(null);
  }

  chooseMerchant(id: string): void {
    this.chosenMerchantId.set(id);
  }
}
