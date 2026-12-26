import { Injectable, computed, inject, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { AuthenticationGateway, Credentials } from './authentication-gateway';
import { Permission, isPlatformPermission } from './permissions';
import { Session, SignInStep } from './session';

/** The signed-in user and the merchant they are working with. Kept in memory only. */
@Injectable({ providedIn: 'root' })
export class SessionStore {
  private readonly gateway = inject(AuthenticationGateway);
  private readonly current = signal<Session | null>(null);
  private readonly missingStep = signal<SignInStep | null>(null);
  private readonly chosenMerchantId = signal<string | null>(null);
  private restoring: Promise<void> | null = null;

  readonly user = computed(() => this.current()?.user ?? null);
  /** Null for everyone who is not Alvor staff. */
  readonly staff = computed(() => this.current()?.staff ?? null);
  readonly merchants = computed(() => this.current()?.merchants ?? []);
  readonly merchant = computed(
    () =>
      this.merchants().find((merchant) => merchant.id === this.chosenMerchantId()) ??
      this.merchants()[0] ??
      null,
  );
  readonly signedIn = computed(() => this.current() !== null);
  /** What the server still wants before the sign-in counts. */
  readonly signInStep = this.missingStep.asReadonly();

  /** Asks the server once whether a session exists. Without an answer, nobody is signed in. */
  restore(): Promise<void> {
    this.restoring ??= firstValueFrom(this.gateway.restore()).then(
      (session) => this.current.set(session),
      () => {
        this.current.set(null);
        // The server could not be reached, which says nothing about the session. Ask again next time.
        this.restoring = null;
      },
    );
    return this.restoring;
  }

  /** Reads the names and permissions again, after a change to them. */
  async refresh(): Promise<void> {
    this.current.set(await firstValueFrom(this.gateway.restore()));
  }

  /** Answers with the step that is missing, or null when the user is signed in. */
  async signIn(credentials: Credentials): Promise<SignInStep | null> {
    const answer = await firstValueFrom(this.gateway.signIn(credentials));
    const step = typeof answer === 'string' ? answer : null;
    this.missingStep.set(step);
    this.current.set(typeof answer === 'string' ? null : answer);
    return step;
  }

  /** Answers with new recovery codes after a first setup. They cannot be read again. */
  async confirmSecondFactor(code: string): Promise<readonly string[]> {
    const { session, recoveryCodes } = await firstValueFrom(this.gateway.confirmSecondFactor(code));
    this.current.set(session);
    this.missingStep.set(null);
    return recoveryCodes;
  }

  /** Fails if the server did not end the session. Hiding that would leave a shared computer open. */
  async signOut(): Promise<void> {
    await firstValueFrom(this.gateway.signOut(), { defaultValue: undefined });
    this.clear();
  }

  /** The server no longer accepts the session. */
  clear(): void {
    this.current.set(null);
    this.missingStep.set(null);
    this.chosenMerchantId.set(null);
  }

  chooseMerchant(id: string): void {
    this.chosenMerchantId.set(id);
  }

  /**
   * Whether the interface should offer something, for the chosen merchant or for staff.
   * It protects nothing: the server checks every request.
   */
  can(permission: Permission): boolean {
    const granted = isPlatformPermission(permission)
      ? this.staff()?.permissions
      : this.merchant()?.permissions;
    return granted?.includes(permission) ?? false;
  }
}
