import { Injectable, inject } from '@angular/core';
import { Observable, map } from 'rxjs';
import {
  CreatedUserResponse,
  CursorPageOfUserDetailsResponse,
  RoleResponse,
  UserDetailsResponse,
} from '@alvorpay/shared/api-contract';
import { CursorPage } from '@alvorpay/shared/models';
import { Api } from '@alvorpay/shared/services';
import { knownValue } from '@alvorpay/shared/utilities';
import { toPage } from '../common/to-page';
import { USER_STATUSES } from '../merchants/merchant';
import { PortalAccount, Role, STAFF_ROLES, StaffRole } from './portal-user';
import { UserQuery, UsersGateway } from './users-gateway';

@Injectable()
export class HttpUsers implements UsersGateway {
  private readonly api = inject(Api);

  users(query: UserQuery): Observable<CursorPage<PortalAccount>> {
    return this.api
      .get<CursorPageOfUserDetailsResponse>('/admin/users', query)
      .pipe(map(toPage(toAccount)));
  }

  inviteStaff(person: { name: string; email: string; role: StaffRole }): Observable<void> {
    return this.api.post<CreatedUserResponse>('/admin/users', person).pipe(map(() => undefined));
  }

  changeStaffRole(id: string, role: StaffRole | null): Observable<void> {
    return this.api.put(`${pathOf(id)}/staff-role`, { role });
  }

  changeUserStatus(id: string, status: 'ACTIVE' | 'DISABLED'): Observable<void> {
    return this.api.put(`${pathOf(id)}/status`, { status });
  }

  resetSecondFactor(id: string): Observable<void> {
    return this.api.delete(`${pathOf(id)}/second-factor`);
  }

  roles(): Observable<readonly Role[]> {
    return this.api.get<readonly RoleResponse[]>('/admin/roles');
  }
}

function pathOf(id: string): string {
  return `/admin/users/${encodeURIComponent(id)}`;
}

function toAccount(dto: UserDetailsResponse): PortalAccount {
  return {
    ...dto,
    status: knownValue(USER_STATUSES, dto.status),
    staffRole: dto.staffRole === null ? null : knownValue(STAFF_ROLES, dto.staffRole),
  };
}
