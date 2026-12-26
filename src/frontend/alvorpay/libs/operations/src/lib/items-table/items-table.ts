import {
  ChangeDetectionStrategy,
  Component,
  computed,
  inject,
  input,
  output,
  signal,
} from '@angular/core';
import { RouterLink } from '@angular/router';
import {
  MAX_RESOLUTION_LENGTH,
  NoteDialog,
  ReconciliationGateway,
  ReconciliationItem,
} from '@alvorpay/administration';
import { SessionStore } from '@alvorpay/authentication';
import {
  Badge,
  Button,
  Cell,
  DataTable,
  TableColumn,
  Toaster,
} from '@alvorpay/design-system/components';
import { Formatter, I18n, defineTranslations } from '@alvorpay/shared/services';
import { Action } from '@alvorpay/shared/ui';
import { RECONCILIATION_NAMES } from '../reconciliation-names';

const TEXTS = defineTranslations({
  pt: {
    caption: 'Linhas comparadas',
    reference: 'Referência',
    finding: 'Resultado',
    state: 'Conclusão',
    open: 'Por resolver',
    resolve: 'Resolver',
    resolveItem: (reference: string) => `Resolver ${reference}`,
    resolveTitle: (reference: string) => `Resolver ${reference}?`,
    explanation: 'Explicação',
    explanationHint: 'Diga o que apurou e o que fez. Fica guardada.',
    warning: 'Resolver só regista a sua explicação. Não altera o pagamento nem movimenta dinheiro.',
    resolved: 'Discrepância resolvida.',
    by: (actor: string, date: string) => `${actor}, ${date}`,
  },
  en: {
    caption: 'Compared lines',
    reference: 'Reference',
    finding: 'Result',
    state: 'Conclusion',
    open: 'To resolve',
    resolve: 'Resolve',
    resolveItem: (reference) => `Resolve ${reference}`,
    resolveTitle: (reference) => `Resolve ${reference}?`,
    explanation: 'Explanation',
    explanationHint: 'Say what you found and what you did. It is kept.',
    warning: 'Resolving only records your explanation. It changes no payment and moves no money.',
    resolved: 'Discrepancy resolved.',
    by: (actor, date) => `${actor}, ${date}`,
  },
});

/** Lines of comparisons. An open discrepancy is resolved with an explanation. */
@Component({
  selector: 'op-items-table',
  imports: [Badge, Button, Cell, DataTable, NoteDialog, RouterLink],
  templateUrl: './items-table.html',
  styleUrl: './items-table.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ItemsTable {
  readonly items = input.required<readonly ReconciliationItem[]>();
  readonly loading = input(false);
  readonly changed = output<void>();
  private readonly gateway = inject(ReconciliationGateway);
  private readonly session = inject(SessionStore);
  private readonly toaster = inject(Toaster);
  private readonly i18n = inject(I18n);
  protected readonly format = inject(Formatter);
  protected readonly text = this.i18n.texts(TEXTS);
  protected readonly names = this.i18n.texts(RECONCILIATION_NAMES);
  protected readonly maxLength = MAX_RESOLUTION_LENGTH;
  protected readonly canWrite = computed(() => this.session.can('platform:reconciliation:write'));
  protected readonly canSeePayments = computed(() => this.session.can('platform:payments:read'));
  protected readonly chosen = signal<ReconciliationItem | null>(null);
  protected readonly resolving = new Action(this.chosen);
  protected readonly columns = computed<readonly TableColumn[]>(() => {
    const text = this.text();
    return [
      { key: 'reference', heading: text.reference },
      { key: 'finding', heading: text.finding },
      { key: 'expected', heading: this.names().expected, numeric: true },
      { key: 'reported', heading: this.names().reported, numeric: true },
      { key: 'state', heading: text.state },
    ];
  });

  protected start(item: ReconciliationItem): void {
    this.chosen.set(item);
  }

  protected async resolve({ id }: ReconciliationItem, resolution: string): Promise<void> {
    if (await this.resolving.run(this.gateway.resolveItem(id, resolution))) {
      this.chosen.set(null);
      this.toaster.show(this.text().resolved);
      this.changed.emit();
    }
  }

  protected resolvedBy({ resolvedBy, resolvedAt }: ReconciliationItem): string {
    return resolvedAt ? this.text().by(resolvedBy ?? '–', this.format.dateTime(resolvedAt)) : '';
  }
}
