import {
  ChangeDetectionStrategy,
  Component,
  computed,
  effect,
  inject,
  input,
  signal,
} from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import {
  AUDIT_ACTION_NAMES,
  AuditEntry,
  AuditGateway,
  MerchantPicker,
  describeAuditAction,
} from '@alvorpay/administration';
import { SessionStore } from '@alvorpay/authentication';
import {
  Button,
  Card,
  Cell,
  DataTable,
  DatePicker,
  EmptyState,
  Field,
  Input,
  Select,
  TableColumn,
} from '@alvorpay/design-system/components';
import { PageContainer, PageHeader } from '@alvorpay/design-system/layouts';
import {
  Clock,
  Formatter,
  I18n,
  cursorList,
  cursorTrail,
  usePageTitle,
} from '@alvorpay/shared/services';
import { ErrorState, ListPagination } from '@alvorpay/shared/ui';
import { AuditEntryDetails } from '../audit-entry-details/audit-entry-details';
import { AUDIT_LOG_TEXTS } from './texts';

interface Filter {
  readonly merchant?: string;
  readonly action?: string;
  readonly actor?: string;
  readonly resourceType?: string;
  readonly resourceId?: string;
  readonly from?: string;
  readonly to?: string;
}

@Component({
  selector: 'op-audit-log-page',
  imports: [
    AuditEntryDetails,
    Button,
    Card,
    Cell,
    DataTable,
    DatePicker,
    EmptyState,
    ErrorState,
    Field,
    Input,
    ListPagination,
    MerchantPicker,
    PageContainer,
    PageHeader,
    ReactiveFormsModule,
    RouterLink,
    Select,
  ],
  templateUrl: './audit-log.html',
  styleUrl: './audit-log.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AuditLogPage {
  // From the address.
  readonly merchant = input<string>();
  readonly action = input<string>();
  readonly actor = input<string>();
  readonly resourceType = input<string>();
  readonly resourceId = input<string>();
  readonly from = input<string>();
  readonly to = input<string>();
  readonly cursor = input([], { transform: cursorTrail });

  private readonly gateway = inject(AuditGateway);
  private readonly session = inject(SessionStore);
  private readonly i18n = inject(I18n);
  private readonly actionNames = this.i18n.texts(AUDIT_ACTION_NAMES);
  protected readonly format = inject(Formatter);
  protected readonly text = this.i18n.texts(AUDIT_LOG_TEXTS);
  protected readonly today = inject(Clock).today();
  protected readonly canSeeMerchants = computed(() => this.session.can('platform:merchants:read'));
  protected readonly shown = signal<AuditEntry | null>(null);
  protected readonly form = new FormGroup({
    actor: new FormControl('', { nonNullable: true }),
    resourceType: new FormControl('', { nonNullable: true }),
    resourceId: new FormControl('', { nonNullable: true }),
    from: new FormControl('', { nonNullable: true }),
    to: new FormControl('', { nonNullable: true }),
  });
  private readonly current = computed<Filter>(() => ({
    merchant: this.merchant() || undefined,
    action: this.action() || undefined,
    actor: this.actor() || undefined,
    resourceType: this.resourceType() || undefined,
    resourceId: this.resourceId() || undefined,
    from: this.from() || undefined,
    to: this.to() || undefined,
  }));
  protected readonly filtered = computed(() => Object.values(this.current()).some(Boolean));
  protected readonly actions = computed(() => [
    { value: '', label: this.text().allActions },
    ...Object.entries(this.actionNames()).map(([value, label]) => ({ value, label })),
  ]);
  protected readonly list = cursorList<AuditEntry, Filter>({
    path: '/audit-logs',
    pageSize: 20,
    cursor: this.cursor,
    filter: this.current,
    load: (query) => this.gateway.entries(query),
  });
  protected readonly columns = computed<readonly TableColumn[]>(() => {
    const text = this.text();
    return [
      { key: 'date', heading: text.date },
      { key: 'action', heading: text.action },
      { key: 'merchant', heading: text.merchant },
      { key: 'actor', heading: text.actor },
      { key: 'resource', heading: text.resource },
      { key: 'details', heading: text.details },
    ];
  });

  constructor() {
    usePageTitle(() => this.text().title);
    effect(() => {
      const { actor = '', resourceType = '', resourceId = '', from = '', to = '' } = this.current();
      this.form.setValue({ actor, resourceType, resourceId, from, to });
    });
  }

  protected apply(): void {
    const { actor, resourceType, resourceId, from, to } = this.form.getRawValue();
    this.narrow({
      actor: actor.trim(),
      resourceType: resourceType.trim(),
      resourceId: resourceId.trim(),
      from,
      to,
    });
  }

  protected narrow(change: Filter): void {
    this.list.filter({ ...this.current(), ...change });
  }

  protected describe(action: string): string {
    return describeAuditAction(action, this.actionNames());
  }
}
