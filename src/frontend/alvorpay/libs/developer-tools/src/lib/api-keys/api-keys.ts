import { ChangeDetectionStrategy, Component, computed, inject, linkedSignal } from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import { FormControl, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { Observable } from 'rxjs';
import { ApplicationPicker, ApplicationStore } from '@alvorpay/applications';
import { SessionStore } from '@alvorpay/authentication';
import {
  Alert,
  Badge,
  Button,
  Card,
  Cell,
  CheckboxGroup,
  ConfirmDialog,
  DataTable,
  Dialog,
  EmptyState,
  TableColumn,
  Toaster,
} from '@alvorpay/design-system/components';
import { PageContainer, PageHeader } from '@alvorpay/design-system/layouts';
import { Formatter, I18n, usePageTitle } from '@alvorpay/shared/services';
import { Action, ErrorState, NewSecret } from '@alvorpay/shared/ui';
import { ApiKey, ApiKeysGateway, KEY_SCOPES, KeyScope, MAX_ACTIVE_KEYS } from './api-keys-gateway';
import { API_KEYS_TEXTS } from './texts';

@Component({
  selector: 'dt-api-keys-page',
  imports: [
    Alert,
    ApplicationPicker,
    Badge,
    Button,
    Card,
    Cell,
    CheckboxGroup,
    ConfirmDialog,
    DataTable,
    Dialog,
    EmptyState,
    ErrorState,
    NewSecret,
    PageContainer,
    PageHeader,
    ReactiveFormsModule,
  ],
  templateUrl: './api-keys.html',
  styleUrl: './api-keys.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ApiKeysPage {
  private readonly gateway = inject(ApiKeysGateway);
  private readonly toaster = inject(Toaster);
  protected readonly applicationId = inject(ApplicationStore).selectedId;
  private readonly session = inject(SessionStore);
  protected readonly canWrite = computed(() => this.session.can('credentials:write'));
  protected readonly format = inject(Formatter);
  protected readonly text = inject(I18n).texts(API_KEYS_TEXTS);

  protected readonly resource = rxResource({
    params: () => this.applicationId(),
    stream: ({ params }) => this.gateway.list(params),
  });
  protected readonly keys = computed(() => (this.resource.hasValue() ? this.resource.value() : []));
  protected readonly loading = computed(
    () => this.resource.isLoading() && !this.resource.hasValue(),
  );
  protected readonly isFull = computed(
    () => this.keys().filter((key) => key.revokedAt === null).length >= MAX_ACTIVE_KEYS,
  );
  protected readonly columns = computed<readonly TableColumn[]>(() => {
    const text = this.text();
    return [
      { key: 'keyId', heading: text.keyId },
      { key: 'scopes', heading: text.scopes },
      { key: 'status', heading: text.status },
      { key: 'createdAt', heading: text.createdAt },
      { key: 'lastUsedAt', heading: text.lastUsedAt },
      ...(this.canWrite() ? [{ key: 'actions', heading: text.actions }] : []),
    ];
  });

  protected readonly scopes = computed(() =>
    KEY_SCOPES.map((scope) => ({
      value: scope,
      label: this.text().scopeNames[scope],
      hint: scope,
    })),
  );
  protected readonly form = new FormGroup({
    scopes: new FormControl<readonly string[]>(KEY_SCOPES, {
      nonNullable: true,
      validators: ({ value }) => (value.length > 0 ? null : { required: true }),
    }),
  });

  // These belong to one application, and must not outlive a change of it.
  protected readonly action = new Action(this.applicationId);
  protected readonly choosing = linkedSignal({
    source: this.applicationId,
    computation: () => false,
  });
  protected readonly newKey = linkedSignal({
    source: this.applicationId,
    computation: (): string | null => null,
  });
  protected readonly rotating = linkedSignal({
    source: this.applicationId,
    computation: (): ApiKey | null => null,
  });
  protected readonly revoking = linkedSignal({
    source: this.applicationId,
    computation: (): ApiKey | null => null,
  });

  constructor() {
    usePageTitle(() => this.text().title);
  }

  protected choose(): void {
    this.form.reset();
    this.action.clear();
    this.choosing.set(true);
  }

  protected async create(): Promise<void> {
    this.form.markAllAsTouched();
    if (this.form.valid) {
      const scopes = this.form.getRawValue().scopes as readonly KeyScope[];
      await this.issue((applicationId) => this.gateway.create(applicationId, scopes));
      this.choosing.set(false);
    }
  }

  protected async rotate(): Promise<void> {
    const key = this.rotating();
    if (key) {
      await this.issue((applicationId) => this.gateway.rotate(applicationId, key.id));
      this.rotating.set(null);
    }
  }

  protected async revoke(): Promise<void> {
    const key = this.revoking();
    const applicationId = this.applicationId();
    if (key && applicationId) {
      const done = await this.action.run(this.gateway.revoke(applicationId, key.id));
      this.revoking.set(null);
      if (done) {
        this.toaster.show(this.text().revokeDone);
      }
      this.resource.reload();
    }
  }

  private async issue(send: (applicationId: string) => Observable<string>): Promise<void> {
    const applicationId = this.applicationId();
    if (applicationId) {
      const done = await this.action.run(send(applicationId));
      if (done) {
        this.newKey.set(done.value);
      }
      this.resource.reload();
    }
  }
}
