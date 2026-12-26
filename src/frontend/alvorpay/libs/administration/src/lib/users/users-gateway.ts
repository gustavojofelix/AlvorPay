import { Observable } from 'rxjs';
import { CursorPage } from '@alvorpay/shared/models';
import { PageRequest } from '@alvorpay/shared/services';
import { PortalAccount, Role, StaffRole } from './portal-user';

export interface UserQuery extends PageRequest {
  /** The whole address. */
  readonly email?: string;
  /** Only Alvor staff, or only everyone else. */
  readonly staff?: boolean;
}

export abstract class UsersGateway {
  /** Newest first. */
  abstract users(query: UserQuery): Observable<CursorPage<PortalAccount>>;
  /** Sends an email. */
  abstract inviteStaff(person: { name: string; email: string; role: StaffRole }): Observable<void>;
  /** Null takes the person off the team. */
  abstract changeStaffRole(id: string, role: StaffRole | null): Observable<void>;
  /** Disabling ends every session of the person. */
  abstract changeUserStatus(id: string, status: 'ACTIVE' | 'DISABLED'): Observable<void>;
  /** Ends every session of the person, who must set up an authenticator app again. */
  abstract resetSecondFactor(id: string): Observable<void>;
  abstract roles(): Observable<readonly Role[]>;
}
