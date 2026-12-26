import {
  ChangeDetectionStrategy,
  Component,
  computed,
  inject,
  input,
  linkedSignal,
} from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import {
  MAX_NAME_LENGTH,
  MerchantAdministrationGateway,
  ROLE_NAMES,
  StatusBadge,
  describeCode,
} from '@alvorpay/administration';
import { SessionStore } from '@alvorpay/authentication';
import {
  Alert,
  Button,
  Card,
  Cell,
  DataTable,
  Dialog,
  EmptyState,
  Field,
  Input,
  TableColumn,
  Toaster,
} from '@alvorpay/design-system/components';
import { Formatter, I18n } from '@alvorpay/shared/services';
import { Action, ErrorState } from '@alvorpay/shared/ui';
import { MERCHANT_MEMBERS_TEXTS } from './texts';

/** The people of a merchant. Staff can only read them and invite an owner. */
@Component({
  selector: 'mm-merchant-members',
  imports: [
    Alert,
    Button,
    Card,
    Cell,
    DataTable,
    Dialog,
    EmptyState,
    ErrorState,
    Field,
    Input,
    ReactiveFormsModule,
    StatusBadge,
  ],
  templateUrl: './merchant-members.html',
  styleUrl: './merchant-members.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class MerchantMembers {
  readonly merchantId = input.required<string>();
  private readonly gateway = inject(MerchantAdministrationGateway);
  private readonly session = inject(SessionStore);
  private readonly toaster = inject(Toaster);
  private readonly i18n = inject(I18n);
  private readonly roleNames = this.i18n.texts(ROLE_NAMES);
  protected readonly format = inject(Formatter);
  protected readonly text = this.i18n.texts(MERCHANT_MEMBERS_TEXTS);
  protected readonly formId = 'mm-owner-invitation';
  protected readonly canWrite = computed(() => this.session.can('platform:merchants:write'));
  protected readonly inviting = new Action(this.merchantId);
  protected readonly open = linkedSignal({ source: this.merchantId, computation: () => false });
  protected readonly resource = rxResource({
    params: () => this.merchantId(),
    stream: ({ params }) => this.gateway.members(params),
  });
  protected readonly members = computed(() =>
    this.resource.hasValue() ? this.resource.value() : [],
  );
  protected readonly columns = computed<readonly TableColumn[]>(() => {
    const text = this.text();
    return [
      { key: 'name', heading: text.name },
      { key: 'role', heading: text.role },
      { key: 'status', heading: text.status },
      { key: 'addedAt', heading: text.addedAt },
    ];
  });
  protected readonly form = new FormGroup({
    name: new FormControl('', {
      nonNullable: true,
      validators: [
        Validators.required,
        Validators.pattern(/\S/),
        Validators.maxLength(MAX_NAME_LENGTH),
      ],
    }),
    email: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.email],
    }),
  });

  protected describeRole(role: string): string {
    return describeCode(role, this.roleNames().MERCHANT);
  }

  protected errorOf(name: 'name' | 'email'): string | null {
    const control = this.form.controls[name];
    return control.touched && control.invalid ? this.text()[`${name}Error`] : null;
  }

  protected start(): void {
    this.inviting.clear();
    this.form.reset();
    this.open.set(true);
  }

  protected async send(): Promise<void> {
    this.form.markAllAsTouched();
    if (this.form.invalid) {
      return;
    }
    const { name, email } = this.form.getRawValue();
    const person = { name: name.trim(), email: email.trim() };
    if (await this.inviting.run(this.gateway.inviteOwner(this.merchantId(), person))) {
      this.open.set(false);
      this.toaster.show(this.text().invited);
      this.resource.reload();
    }
  }
}
