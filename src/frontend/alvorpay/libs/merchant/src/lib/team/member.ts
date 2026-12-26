import { defineTranslations } from '@alvorpay/shared/services';

export const MEMBER_ROLES = ['OWNER', 'ADMINISTRATOR', 'DEVELOPER', 'FINANCE', 'VIEWER'] as const;
export type MemberRole = (typeof MEMBER_ROLES)[number];

export const MEMBER_STATUSES = ['ACTIVE', 'INVITED', 'DISABLED'] as const;
export type MemberStatus = (typeof MEMBER_STATUSES)[number];

/** Someone who can act for the merchant. */
export interface Member {
  readonly id: string;
  readonly name: string;
  readonly email: string;
  readonly role: MemberRole;
  /** Of the account, which may belong to several merchants. Only Alvor can disable it. */
  readonly status: MemberStatus;
  readonly addedAt: string;
}

export const ROLE_NAMES = defineTranslations({
  pt: {
    OWNER: 'Proprietário',
    ADMINISTRATOR: 'Administrador',
    DEVELOPER: 'Programador',
    FINANCE: 'Finanças',
    VIEWER: 'Leitura',
  },
  en: {
    OWNER: 'Owner',
    ADMINISTRATOR: 'Administrator',
    DEVELOPER: 'Developer',
    FINANCE: 'Finance',
    VIEWER: 'Viewer',
  },
});
