import {
  ChangeDetectionStrategy,
  Component,
  computed,
  inject,
  linkedSignal,
  signal,
} from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import { Observable, firstValueFrom } from 'rxjs';
import { ApplicationPicker, ApplicationStore } from '@alvorpay/applications';
import {
  Alert,
  Badge,
  Button,
  Card,
  Cell,
  ConfirmDialog,
  DataTable,
  EmptyState,
  TableColumn,
  Toaster,
} from '@alvorpay/design-system/components';
import { PageContainer, PageHeader } from '@alvorpay/design-system/layouts';
import { Formatter, I18n, toApiError, usePageTitle } from '@alvorpay/shared/services';
import { ERROR_TEXTS, ErrorState, NewSecret } from '@alvorpay/shared/ui';
import { ApiKey, ApiKeysGateway, MAX_ACTIVE_KEYS } from './api-keys-gateway';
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
    ConfirmDialog,
    DataTable,
    EmptyState,
    ErrorState,
    NewSecret,
    PageContainer,
    PageHeader,
  ],
  templateUrl: './api-keys.html',
  styleUrl: './api-keys.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ApiKeysPage {
  private readonly gateway = inject(ApiKeysGateway);
  private readonly toaster = inject(Toaster);
  private readonly i18n = inject(I18n);
  private readonly errorTexts = this.i18n.texts(ERROR_TEXTS);
  protected readonly applicationId = inject(ApplicationStore).selectedId;
  protected readonly format = inject(Formatter);
  protected readonly text = this.i18n.texts(API_KEYS_TEXTS);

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
      { key: 'environment', heading: text.environment },
      { key: 'status', heading: text.status },
      { key: 'createdAt', heading: text.createdAt },
      { key: 'actions', heading: text.actions },
    ];
  });

  protected readonly busy = signal<'create' | 'revoke' | null>(null);
  // These belong to one application, and must not outlive a change of it.
  protected readonly error = linkedSignal({
    source: this.applicationId,
    computation: (): string | null => null,
  });
  protected readonly newKey = linkedSignal({
    source: this.applicationId,
    computation: (): string | null => null,
  });
  protected readonly revoking = linkedSignal({
    source: this.applicationId,
    computation: (): ApiKey | null => null,
  });

  constructor() {
    usePageTitle(() => this.text().title);
  }

  protected async create(): Promise<void> {
    await this.run(
      'create',
      (applicationId) => this.gateway.create(applicationId),
      (key) => this.newKey.set(key),
    );
  }

  protected async revoke(): Promise<void> {
    const key = this.revoking();
    if (key) {
      await this.run(
        'revoke',
        (applicationId) => this.gateway.revoke(applicationId, key.id),
        () => this.toaster.show(this.text().revokeDone),
      );
      this.revoking.set(null);
    }
  }

  private async run<T>(
    action: 'create' | 'revoke',
    send: (applicationId: string) => Observable<T>,
    done: (value: T) => void,
  ): Promise<void> {
    const applicationId = this.applicationId();
    if (!applicationId || this.busy()) {
      return;
    }
    this.busy.set(action);
    this.error.set(null);
    try {
      const value = await firstValueFrom(send(applicationId), { defaultValue: undefined as T });
      if (this.applicationId() === applicationId) {
        done(value);
      }
    } catch (error) {
      if (this.applicationId() === applicationId) {
        this.error.set(this.errorTexts().kinds[toApiError(error).kind]);
      }
    } finally {
      this.busy.set(null);
      this.resource.reload();
    }
  }
}
