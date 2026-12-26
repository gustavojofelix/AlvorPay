import {
  ChangeDetectionStrategy,
  Component,
  booleanAttribute,
  computed,
  inject,
  input,
  output,
  signal,
} from '@angular/core';
import { RouterLink } from '@angular/router';
import {
  MerchantAdministrationGateway,
  MerchantApplication,
  StatusBadge,
} from '@alvorpay/administration';
import { SessionStore } from '@alvorpay/authentication';
import {
  Alert,
  Button,
  Cell,
  ConfirmDialog,
  DataTable,
  TableColumn,
  Toaster,
} from '@alvorpay/design-system/components';
import { PAYMENT_METHOD_NAMES } from '@alvorpay/payments';
import { Formatter, I18n, defineTranslations } from '@alvorpay/shared/services';
import { Action } from '@alvorpay/shared/ui';

const TEXTS = defineTranslations({
  pt: {
    caption: 'Aplicações',
    name: 'Nome',
    merchant: 'Comerciante',
    activeKeys: 'Chaves ativas',
    createdAt: 'Registada em',
    id: 'ID',
    status: 'Estado',
    methods: 'Métodos',
    everyMethod: 'Todos os do comerciante',
    actions: 'Ações',
    disable: 'Desativar',
    activate: 'Ativar',
    disableOf: (name: string) => `Desativar ${name}`,
    activateOf: (name: string) => `Ativar ${name}`,
    disableWarning:
      'As chaves de API desta aplicação deixam logo de funcionar, até voltar a ser ativada.',
    activateWarning: 'As chaves de API desta aplicação voltam a funcionar.',
    wasDisabled: 'Aplicação desativada.',
    wasActivated: 'Aplicação ativada.',
  },
  en: {
    caption: 'Applications',
    name: 'Name',
    merchant: 'Merchant',
    activeKeys: 'Active keys',
    createdAt: 'Registered on',
    id: 'ID',
    status: 'Status',
    methods: 'Methods',
    everyMethod: 'Every one of the merchant',
    actions: 'Actions',
    disable: 'Disable',
    activate: 'Enable',
    disableOf: (name) => `Disable ${name}`,
    activateOf: (name) => `Enable ${name}`,
    disableWarning: 'The API keys of this application stop working at once, until it is enabled.',
    activateWarning: 'The API keys of this application work again.',
    wasDisabled: 'Application disabled.',
    wasActivated: 'Application enabled.',
  },
});

@Component({
  selector: 'mm-applications-table',
  imports: [Alert, Button, Cell, ConfirmDialog, DataTable, RouterLink, StatusBadge],
  templateUrl: './applications-table.html',
  styleUrl: './applications-table.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ApplicationsTable {
  readonly applications = input.required<readonly MerchantApplication[]>();
  readonly loading = input(false);
  readonly showMerchant = input(false, { transform: booleanAttribute });
  readonly changed = output<void>();
  private readonly gateway = inject(MerchantAdministrationGateway);
  private readonly session = inject(SessionStore);
  private readonly toaster = inject(Toaster);
  protected readonly format = inject(Formatter);
  protected readonly text = inject(I18n).texts(TEXTS);
  private readonly canWrite = computed(() => this.session.can('platform:merchants:write'));
  protected readonly chosen = signal<MerchantApplication | null>(null);
  protected readonly changing = new Action(this.chosen);
  protected readonly columns = computed<readonly TableColumn[]>(() => {
    const text = this.text();
    return [
      { key: 'name', heading: text.name },
      ...(this.showMerchant() ? [{ key: 'merchant', heading: text.merchant }] : []),
      { key: 'status', heading: text.status },
      { key: 'methods', heading: text.methods },
      { key: 'activeKeys', heading: text.activeKeys, numeric: true },
      { key: 'createdAt', heading: text.createdAt },
      { key: 'id', heading: text.id },
      ...(this.canWrite() ? [{ key: 'actions', heading: text.actions }] : []),
    ];
  });

  protected methodsOf({ paymentMethods }: MerchantApplication): string {
    return (
      paymentMethods.map((method) => PAYMENT_METHOD_NAMES[method]).join(', ') ||
      this.text().everyMethod
    );
  }

  protected labelOf({ name, status }: MerchantApplication): string {
    return status === 'ACTIVE' ? this.text().disableOf(name) : this.text().activateOf(name);
  }

  protected async change({ id, status }: MerchantApplication): Promise<void> {
    const next = status === 'ACTIVE' ? 'DISABLED' : 'ACTIVE';
    if (await this.changing.run(this.gateway.changeApplicationStatus(id, next))) {
      this.chosen.set(null);
      this.toaster.show(next === 'ACTIVE' ? this.text().wasActivated : this.text().wasDisabled);
      this.changed.emit();
    }
  }
}
