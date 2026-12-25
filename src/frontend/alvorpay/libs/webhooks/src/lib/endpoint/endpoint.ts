import {
  ChangeDetectionStrategy,
  Component,
  inject,
  input,
  linkedSignal,
  output,
  signal,
} from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import { FormControl, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { Observable, firstValueFrom } from 'rxjs';
import {
  Alert,
  Button,
  Card,
  ConfirmDialog,
  Field,
  Input,
  Skeleton,
  Toaster,
} from '@alvorpay/design-system/components';
import { Formatter, I18n, toApiError } from '@alvorpay/shared/services';
import { ERROR_TEXTS, ErrorState, NewSecret } from '@alvorpay/shared/ui';
import { MAX_ACTIVE_SECRETS } from '../webhook';
import { isAcceptableAddress } from '../webhook-address';
import { WebhooksGateway } from '../webhooks-gateway';
import { ENDPOINT_TEXTS } from './texts';

type Action = 'register' | 'add' | 'revoke' | 'remove';

/** The address and signing secrets of one application. */
@Component({
  selector: 'wh-endpoint',
  imports: [
    Alert,
    Button,
    Card,
    ConfirmDialog,
    ErrorState,
    Field,
    Input,
    NewSecret,
    ReactiveFormsModule,
    Skeleton,
  ],
  templateUrl: './endpoint.html',
  styleUrl: './endpoint.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class Endpoint {
  readonly applicationId = input.required<string>();
  /** The address was registered or removed, which can change the deliveries. */
  readonly changed = output<void>();
  private readonly gateway = inject(WebhooksGateway);
  private readonly toaster = inject(Toaster);
  private readonly i18n = inject(I18n);
  protected readonly format = inject(Formatter);
  protected readonly text = this.i18n.texts(ENDPOINT_TEXTS);
  protected readonly errorTexts = this.i18n.texts(ERROR_TEXTS);
  protected readonly maxSecrets = MAX_ACTIVE_SECRETS;

  protected readonly form = new FormGroup({
    url: new FormControl('', {
      nonNullable: true,
      validators: (control) => (isAcceptableAddress(control.value.trim()) ? null : { url: true }),
    }),
  });
  protected readonly resource = rxResource({
    params: () => this.applicationId(),
    stream: ({ params }) => this.gateway.endpoint(params),
  });
  protected readonly busy = signal<Action | null>(null);
  // These belong to one application, and must not outlive a change of it.
  protected readonly error = linkedSignal({
    source: this.applicationId,
    computation: (): string | null => null,
  });
  protected readonly newSecret = linkedSignal({
    source: this.applicationId,
    computation: (): string | null => null,
  });
  protected readonly revoking = linkedSignal({
    source: this.applicationId,
    computation: (): string | null => null,
  });
  protected readonly removing = linkedSignal({
    source: this.applicationId,
    computation: () => false,
  });

  protected async register(): Promise<void> {
    this.form.markAllAsTouched();
    if (this.form.invalid) {
      return;
    }
    const url = this.form.getRawValue().url.trim();
    if (await this.create('register', (id) => this.gateway.register(id, url))) {
      this.form.reset();
      this.changed.emit();
    }
  }

  protected addSecret(): Promise<boolean> {
    return this.create('add', (id) => this.gateway.addSecret(id));
  }

  protected async revoke(): Promise<void> {
    const secretId = this.revoking();
    if (secretId === null) {
      return;
    }
    const done = await this.run('revoke', (id) => this.gateway.revokeSecret(id, secretId));
    this.revoking.set(null);
    if (done) {
      this.toaster.show(this.text().revoked);
    }
  }

  protected async remove(): Promise<void> {
    const done = await this.run('remove', (id) => this.gateway.remove(id));
    this.removing.set(false);
    if (done) {
      this.toaster.show(this.text().removed);
      this.changed.emit();
    }
  }

  private async create(
    action: Action,
    send: (applicationId: string) => Observable<string>,
  ): Promise<boolean> {
    const done = await this.run(action, send);
    if (done) {
      this.newSecret.set(done.value);
    }
    return done !== null;
  }

  /** Null when it failed, or when another application was opened in the meantime. */
  private async run<T>(
    action: Action,
    send: (applicationId: string) => Observable<T>,
  ): Promise<{ readonly value: T } | null> {
    if (this.busy()) {
      return null;
    }
    const applicationId = this.applicationId();
    const isCurrent = () => this.applicationId() === applicationId;
    this.busy.set(action);
    this.error.set(null);
    try {
      const value = await firstValueFrom(send(applicationId), {
        defaultValue: undefined as T,
      });
      return isCurrent() ? { value } : null;
    } catch (error) {
      if (isCurrent()) {
        this.error.set(this.errorTexts().kinds[toApiError(error).kind]);
      }
      return null;
    } finally {
      this.busy.set(null);
      this.resource.reload();
    }
  }
}
