import { Observable } from 'rxjs';
import { Member, MemberRole } from './member';

export interface Invitation {
  readonly name: string;
  readonly email: string;
  readonly role: MemberRole;
}

/** The people who can act for one merchant. */
export abstract class TeamGateway {
  abstract members(merchantId: string): Observable<readonly Member[]>;
  /** The person receives an email. Someone with an account already joins at once. */
  abstract invite(merchantId: string, invitation: Invitation): Observable<void>;
  abstract changeRole(merchantId: string, memberId: string, role: MemberRole): Observable<void>;
  abstract remove(merchantId: string, memberId: string): Observable<void>;
}
