import { ChangeDetectionStrategy, Component, computed, inject } from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import { ROLE_NAMES, UsersGateway, describeCode } from '@alvorpay/administration';
import { Card, EmptyState, Skeleton } from '@alvorpay/design-system/components';
import { PageContainer, PageHeader } from '@alvorpay/design-system/layouts';
import { I18n, usePageTitle } from '@alvorpay/shared/services';
import { ErrorState } from '@alvorpay/shared/ui';
import { ROLES_TEXTS } from './texts';

/** What each role may do, as the server lists it. */
@Component({
  selector: 'op-roles-page',
  imports: [Card, EmptyState, ErrorState, PageContainer, PageHeader, Skeleton],
  templateUrl: './roles.html',
  styleUrl: './roles.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class RolesPage {
  private readonly gateway = inject(UsersGateway);
  private readonly i18n = inject(I18n);
  private readonly names = this.i18n.texts(ROLE_NAMES);
  protected readonly text = this.i18n.texts(ROLES_TEXTS);
  protected readonly resource = rxResource({ stream: () => this.gateway.roles() });
  protected readonly breadcrumbs = computed(() => [
    { label: this.text().users, link: '/users' },
    { label: this.text().title },
  ]);
  protected readonly groups = computed(() => {
    const roles = this.resource.hasValue() ? this.resource.value() : [];
    const names: Readonly<Record<string, Readonly<Record<string, string>>>> = this.names();
    return [...new Set(roles.map(({ kind }) => kind))].map((kind) => ({
      kind,
      name: describeCode(kind, this.text().kinds),
      roles: roles
        .filter((role) => role.kind === kind)
        .map((role) => ({ ...role, label: describeCode(role.name, names[kind] ?? {}) })),
    }));
  });

  constructor() {
    usePageTitle(() => this.text().title);
  }

  protected describe(permission: string): string {
    return describeCode(permission, this.text().permissions);
  }
}
