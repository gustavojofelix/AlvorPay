import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiError, CursorPage } from '@alvorpay/shared/models';
import { UserStatus } from '../merchants/merchant';
import { PortalAccount, Role, StaffRole } from '../users/portal-user';
import { UserQuery, UsersGateway } from '../users/users-gateway';
import { DemoAdministration } from './demo-administration';
import { newestFirst } from './demo-pages';

const READER = [
  'platform:dashboard:read',
  'platform:merchants:read',
  'platform:payments:read',
  'platform:providers:read',
  'platform:webhooks:read',
];
const OPERATIONS = [
  ...READER,
  'platform:merchants:write',
  'platform:reviews:write',
  'platform:webhooks:write',
  'platform:reconciliation:read',
  'platform:audit:read',
];
const FINANCE = [
  ...READER,
  'platform:reviews:write',
  'platform:reconciliation:read',
  'platform:reconciliation:write',
  'platform:billing:read',
  'platform:billing:write',
];
const ADMINISTRATOR = [
  ...new Set([
    ...OPERATIONS,
    ...FINANCE,
    'platform:providers:write',
    'platform:users:read',
    'platform:users:write',
  ]),
];

const CREATED_AT = '2026-01-05T08:00:00Z';

function example(
  number: number,
  name: string,
  staffRole: StaffRole | null,
  status: UserStatus = 'ACTIVE',
): PortalAccount {
  return {
    id: `demo-user-${number}`,
    name,
    email: `utilizador${number}@exemplo.co.mz`,
    status,
    staffRole,
    hasSecondFactor: staffRole !== null && status === 'ACTIVE',
    createdAt: CREATED_AT,
  };
}

@Injectable()
export class DemoUsers implements UsersGateway {
  private readonly administration = inject(DemoAdministration);
  private accounts: readonly PortalAccount[] = [
    example(1, 'Administrador Exemplo', 'ADMINISTRATOR'),
    example(2, 'Operações Exemplo', 'OPERATIONS'),
    example(3, 'Finanças Exemplo', 'FINANCE'),
    example(4, 'Apoio Exemplo', 'SUPPORT', 'INVITED'),
    example(5, 'Proprietário Exemplo', null),
  ];

  users({ email, staff, ...page }: UserQuery): Observable<CursorPage<PortalAccount>> {
    return this.administration.answer(() =>
      newestFirst(
        this.accounts.filter(
          (account) =>
            (!email || account.email === email.trim().toLowerCase()) &&
            (staff === undefined || (account.staffRole !== null) === staff),
        ),
        page,
      ),
    );
  }

  inviteStaff({ name, email, role }: { name: string; email: string; role: StaffRole }) {
    return this.administration.answer(() => {
      const earlier = this.accounts.find((account) => account.email === email);
      if (earlier) {
        throw new ApiError(
          'conflict',
          earlier.staffRole ? 'ALREADY_STAFF' : 'SEPARATE_ACCOUNT_REQUIRED',
        );
      }
      const account: PortalAccount = {
        ...example(this.accounts.length + 1, name.trim(), role, 'INVITED'),
        email,
        createdAt: this.administration.now(),
      };
      this.accounts = [...this.accounts, account];
      this.administration.record('staff.added', 'user', account.id, null, { role });
    });
  }

  changeStaffRole(id: string, staffRole: StaffRole | null): Observable<void> {
    return this.change(id, { staffRole }, 'staff.role-changed');
  }

  changeUserStatus(id: string, status: 'ACTIVE' | 'DISABLED'): Observable<void> {
    return this.change(id, { status }, status === 'ACTIVE' ? 'user.enabled' : 'user.disabled');
  }

  resetSecondFactor(id: string): Observable<void> {
    return this.change(id, { hasSecondFactor: false }, 'user.second-factor-reset');
  }

  roles(): Observable<readonly Role[]> {
    return this.administration.answer(() => [
      { kind: 'STAFF', name: 'ADMINISTRATOR', permissions: ADMINISTRATOR },
      { kind: 'STAFF', name: 'OPERATIONS', permissions: OPERATIONS },
      { kind: 'STAFF', name: 'FINANCE', permissions: FINANCE },
      { kind: 'STAFF', name: 'SUPPORT', permissions: READER },
    ]);
  }

  private change(id: string, change: Partial<PortalAccount>, action: string): Observable<void> {
    return this.administration.answer(() => {
      if (!this.accounts.some((account) => account.id === id)) {
        throw new ApiError('not-found', 'USER_NOT_FOUND');
      }
      this.accounts = this.accounts.map((account) =>
        account.id === id ? { ...account, ...change } : account,
      );
      this.administration.record(action, 'user', id, null);
    });
  }
}
