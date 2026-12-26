import { Injectable, inject } from '@angular/core';
import { Observable, map } from 'rxjs';
import { CreatedUserResponse, MemberResponse } from '@alvorpay/shared/api-contract';
import { Api } from '@alvorpay/shared/services';
import { knownValue } from '@alvorpay/shared/utilities';
import { MEMBER_ROLES, MEMBER_STATUSES, Member, MemberRole } from './member';
import { Invitation, TeamGateway } from './team-gateway';

@Injectable()
export class HttpTeam implements TeamGateway {
  private readonly api = inject(Api);

  members(merchantId: string): Observable<readonly Member[]> {
    return this.api
      .get<readonly MemberResponse[]>(pathOf(merchantId))
      .pipe(map((members) => members.map(toMember)));
  }

  invite(merchantId: string, invitation: Invitation): Observable<void> {
    return this.api
      .post<CreatedUserResponse>(pathOf(merchantId), invitation)
      .pipe(map(() => undefined));
  }

  changeRole(merchantId: string, memberId: string, role: MemberRole): Observable<void> {
    return this.api.put(`${pathOf(merchantId)}/${memberId}`, { role });
  }

  remove(merchantId: string, memberId: string): Observable<void> {
    return this.api.delete(`${pathOf(merchantId)}/${memberId}`);
  }
}

function pathOf(merchantId: string): string {
  return `/portal/merchants/${merchantId}/members`;
}

function toMember({ userId, ...member }: MemberResponse): Member {
  return {
    ...member,
    id: userId,
    role: knownValue(MEMBER_ROLES, member.role),
    status: knownValue(MEMBER_STATUSES, member.status),
  };
}
