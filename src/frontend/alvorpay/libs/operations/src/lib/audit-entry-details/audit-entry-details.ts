import { ChangeDetectionStrategy, Component, computed, inject, input, output } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AUDIT_ACTION_NAMES, AuditEntry, describeAuditAction } from '@alvorpay/administration';
import { Dialog } from '@alvorpay/design-system/components';
import { Formatter, I18n, defineTranslations } from '@alvorpay/shared/services';

const TEXTS = defineTranslations({
  pt: {
    date: 'Data',
    code: 'Ação registada',
    actor: 'Quem',
    resource: 'Objeto',
    origin: 'Origem',
    ipAddress: 'Endereço IP',
    unknown: 'Desconhecido',
    correlationId: 'ID de correlação',
  },
  en: {
    date: 'Date',
    code: 'Recorded action',
    actor: 'Who',
    resource: 'Object',
    origin: 'Origin',
    ipAddress: 'IP address',
    unknown: 'Unknown',
    correlationId: 'Correlation ID',
  },
});

/** Everything that was recorded about one action. */
@Component({
  selector: 'op-audit-entry-details',
  imports: [Dialog, RouterLink],
  templateUrl: './audit-entry-details.html',
  styleUrl: './audit-entry-details.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AuditEntryDetails {
  readonly entry = input.required<AuditEntry>();
  readonly closed = output<void>();
  private readonly i18n = inject(I18n);
  private readonly names = this.i18n.texts(AUDIT_ACTION_NAMES);
  protected readonly format = inject(Formatter);
  protected readonly text = this.i18n.texts(TEXTS);
  protected readonly action = computed(() =>
    describeAuditAction(this.entry().action, this.names()),
  );
  protected readonly details = computed(() =>
    Object.entries(this.entry().details ?? {}).map(([name, value]) => ({ name, value })),
  );
}
