import {
  ChangeDetectionStrategy,
  Component,
  computed,
  effect,
  inject,
  input,
  signal,
} from '@angular/core';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { PortalAccount, ROLE_NAMES, StatusBadge, UsersGateway } from '@alvorpay/administration';
import { SessionStore } from '@alvorpay/authentication';
import {
  Button,
  Card,
  Cell,
  DataTable,
  EmptyState,
  SearchInput,
  Select,
  TableColumn,
} from '@alvorpay/design-system/components';
import { PageContainer, PageHeader } from '@alvorpay/design-system/layouts';
import { Formatter, I18n, cursorList, cursorTrail, usePageTitle } from '@alvorpay/shared/services';
import { ErrorState, ListPagination } from '@alvorpay/shared/ui';
import { StaffInvitation } from '../staff-invitation/staff-invitation';
import { UserActions } from '../user-actions/user-actions';
import { USERS_TEXTS } from './texts';

type StaffFilter = 'yes' | 'no';

interface Filter {
  readonly email?: string;
  readonly staff?: StaffFilter;
}

function knownStaff(value: string | undefined): StaffFilter | undefined {
  return value === 'yes' || value === 'no' ? value : undefined;
}

@Component({
  selector: 'op-users-page',
  imports: [
    Button,
    Card,
    Cell,
    DataTable,
    EmptyState,
    ErrorState,
    ListPagination,
    PageContainer,
    PageHeader,
    ReactiveFormsModule,
    RouterLink,
    SearchInput,
    Select,
    StaffInvitation,
    StatusBadge,
    UserActions,
  ],
  templateUrl: './users.html',
  styleUrl: './users.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class UsersPage {
  // From the address.
  readonly email = input<string>();
  readonly staff = input(undefined, { transform: knownStaff });
  readonly cursor = input([], { transform: cursorTrail });

  private readonly gateway = inject(UsersGateway);
  private readonly session = inject(SessionStore);
  private readonly i18n = inject(I18n);
  protected readonly format = inject(Formatter);
  protected readonly text = this.i18n.texts(USERS_TEXTS);
  protected readonly roleNames = this.i18n.texts(ROLE_NAMES);
  protected readonly search = new FormControl('', { nonNullable: true });
  protected readonly canWrite = computed(() => this.session.can('platform:users:write'));
  /** The server lets nobody change their own access. */
  protected readonly ownId = computed(() => this.session.user()?.id);
  protected readonly managed = signal<PortalAccount | null>(null);

  private readonly current = computed<Filter>(() => ({
    email: this.email() || undefined,
    staff: this.staff(),
  }));
  protected readonly filtered = computed(() => Object.values(this.current()).some(Boolean));
  protected readonly choices = computed(() => {
    const text = this.text();
    return [
      { value: '', label: text.everyone },
      { value: 'yes', label: text.onlyStaff },
      { value: 'no', label: text.onlyOthers },
    ];
  });
  protected readonly list = cursorList<PortalAccount, Filter>({
    path: '/users',
    pageSize: 20,
    cursor: this.cursor,
    filter: this.current,
    load: ({ staff, ...query }) =>
      this.gateway.users({ ...query, staff: staff && staff === 'yes' }),
  });
  protected readonly columns = computed<readonly TableColumn[]>(() => {
    const text = this.text();
    return [
      { key: 'name', heading: text.name },
      { key: 'role', heading: text.role },
      { key: 'status', heading: text.status },
      { key: 'secondFactor', heading: text.secondFactor },
      { key: 'createdAt', heading: text.createdAt },
      ...(this.canWrite() ? [{ key: 'actions', heading: text.manage }] : []),
    ];
  });

  constructor() {
    usePageTitle(() => this.text().title);
    effect(() => this.search.setValue(this.email() ?? ''));
  }

  protected find(): void {
    this.list.filter({ ...this.current(), email: this.search.value.trim() });
  }

  protected chooseStaff(value: string): void {
    this.list.filter({ ...this.current(), staff: knownStaff(value) });
  }

  protected finish(): void {
    this.managed.set(null);
    this.list.reload();
  }
}
