import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import {
  AUDIT_ACTION_NAMES,
  AuditEntry,
  AuditGateway,
  describeAuditAction,
} from '@alvorpay/administration';
import {
  Button,
  Card,
  Cell,
  DataTable,
  EmptyState,
  TableColumn,
} from '@alvorpay/design-system/components';
import { PageContainer, PageHeader } from '@alvorpay/design-system/layouts';
import { Formatter, I18n, cursorList, cursorTrail, usePageTitle } from '@alvorpay/shared/services';
import { ErrorState, ListPagination } from '@alvorpay/shared/ui';
import { AUDIT_LOG_TEXTS } from './texts';

@Component({
  selector: 'op-audit-log-page',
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
    RouterLink,
  ],
  templateUrl: './audit-log.html',
  styleUrl: './audit-log.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AuditLogPage {
  // From the address.
  readonly merchant = input<string>();
  readonly cursor = input([], { transform: cursorTrail });

  private readonly gateway = inject(AuditGateway);
  private readonly i18n = inject(I18n);
  private readonly actionNames = this.i18n.texts(AUDIT_ACTION_NAMES);
  protected readonly format = inject(Formatter);
  protected readonly text = this.i18n.texts(AUDIT_LOG_TEXTS);
  protected readonly list = cursorList<AuditEntry, { readonly merchant?: string }>({
    path: '/audit-logs',
    pageSize: 20,
    cursor: this.cursor,
    filter: () => ({ merchant: this.merchant() || undefined }),
    load: (query) => this.gateway.entries(query),
  });
  protected readonly columns = computed<readonly TableColumn[]>(() => {
    const text = this.text();
    return [
      { key: 'date', heading: text.date },
      { key: 'action', heading: text.action },
      { key: 'merchant', heading: text.merchant },
      { key: 'actor', heading: text.actor },
      { key: 'origin', heading: text.origin },
      { key: 'resource', heading: text.resource },
    ];
  });

  constructor() {
    usePageTitle(() => this.text().title);
  }

  protected describe(action: string): string {
    return describeAuditAction(action, this.actionNames());
  }
}
