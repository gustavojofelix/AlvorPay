import { ChangeDetectionStrategy, Component, computed, inject, linkedSignal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { Application, ApplicationStore, ApplicationsGateway } from '@alvorpay/applications';
import { SessionStore } from '@alvorpay/authentication';
import {
  Alert,
  Badge,
  Button,
  Card,
  Cell,
  CheckboxGroup,
  ConfirmDialog,
  DataTable,
  Dialog,
  EmptyState,
  Field,
  Input,
  TableColumn,
  TextArea,
  Toaster,
} from '@alvorpay/design-system/components';
import { PageContainer, PageHeader } from '@alvorpay/design-system/layouts';
import { PAYMENT_METHODS, PAYMENT_METHOD_NAMES, PaymentMethod } from '@alvorpay/payments';
import { Formatter, I18n, usePageTitle } from '@alvorpay/shared/services';
import { Action, ErrorState } from '@alvorpay/shared/ui';
import { APPLICATIONS_TEXTS } from './texts';

const LONGEST_NAME = 200;
const LONGEST_DESCRIPTION = 500;

/** The systems of the merchant that use the API. */
@Component({
  selector: 'mc-applications-page',
  imports: [
    Alert,
    Badge,
    Button,
    Card,
    Cell,
    CheckboxGroup,
    ConfirmDialog,
    DataTable,
    Dialog,
    EmptyState,
    ErrorState,
    Field,
    Input,
    PageContainer,
    PageHeader,
    ReactiveFormsModule,
    RouterLink,
    TextArea,
  ],
  templateUrl: './applications.html',
  styleUrl: './applications.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ApplicationsPage {
  private readonly gateway = inject(ApplicationsGateway);
  private readonly session = inject(SessionStore);
  private readonly toaster = inject(Toaster);
  private readonly merchantId = computed(() => this.session.merchant()?.id);
  protected readonly store = inject(ApplicationStore);
  protected readonly format = inject(Formatter);
  protected readonly text = inject(I18n).texts(APPLICATIONS_TEXTS);
  protected readonly canWrite = computed(() => this.session.can('applications:write'));
  protected readonly canSeeKeys = computed(() => this.session.can('credentials:read'));
  protected readonly loading = computed(
    () => this.store.resource.isLoading() && !this.store.resource.hasValue(),
  );
  protected readonly methods = PAYMENT_METHODS.map((method) => ({
    value: method,
    label: PAYMENT_METHOD_NAMES[method],
  }));
  protected readonly columns = computed<readonly TableColumn[]>(() => {
    const text = this.text();
    return [
      { key: 'name', heading: text.name },
      { key: 'status', heading: text.status },
      { key: 'methods', heading: text.methods },
      { key: 'keys', heading: text.keys, numeric: true },
      { key: 'createdAt', heading: text.createdAt },
      ...(this.canWrite() ? [{ key: 'actions', heading: text.actions }] : []),
    ];
  });

  protected readonly form = new FormGroup({
    name: new FormControl('', {
      nonNullable: true,
      validators: [
        Validators.required,
        Validators.pattern(/\S/),
        Validators.maxLength(LONGEST_NAME),
      ],
    }),
    description: new FormControl('', {
      nonNullable: true,
      validators: Validators.maxLength(LONGEST_DESCRIPTION),
    }),
    paymentMethods: new FormControl<readonly string[]>([], { nonNullable: true }),
  });
  // These belong to one merchant, and must not outlive a change of it.
  protected readonly action = new Action(this.merchantId);
  protected readonly open = linkedSignal({ source: this.merchantId, computation: () => false });
  /** Null while the form is for a new application. */
  protected readonly edited = linkedSignal({
    source: this.merchantId,
    computation: (): Application | null => null,
  });
  protected readonly disabling = linkedSignal({
    source: this.merchantId,
    computation: (): Application | null => null,
  });

  constructor() {
    usePageTitle(() => this.text().title);
  }

  protected methodNames({ paymentMethods }: Application): string {
    return paymentMethods.length === 0
      ? this.text().allMethods
      : paymentMethods.map((method) => PAYMENT_METHOD_NAMES[method]).join(', ');
  }

  protected start(application: Application | null): void {
    this.action.clear();
    this.edited.set(application);
    this.form.reset({
      name: application?.name ?? '',
      description: application?.description ?? '',
      paymentMethods: application?.paymentMethods ?? [],
    });
    this.open.set(true);
  }

  protected async save(): Promise<void> {
    this.form.markAllAsTouched();
    const merchantId = this.merchantId();
    if (this.form.invalid || !merchantId) {
      return;
    }
    const { name, description, paymentMethods } = this.form.getRawValue();
    const edited = this.edited();
    const done = edited
      ? await this.action.run(
          this.gateway.update(merchantId, edited.id, {
            name: name.trim(),
            description: description.trim() || null,
            paymentMethods: paymentMethods as readonly PaymentMethod[],
          }),
        )
      : await this.action.run(this.gateway.create(merchantId, name.trim()));
    if (done) {
      this.open.set(false);
      this.toaster.show(edited ? this.text().saved : this.text().created);
      this.store.resource.reload();
    }
  }

  protected async changeStatus({ id, status }: Application): Promise<void> {
    const merchantId = this.merchantId();
    if (merchantId) {
      const next = status === 'ACTIVE' ? 'DISABLED' : 'ACTIVE';
      const done = await this.action.run(this.gateway.changeStatus(merchantId, id, next));
      this.disabling.set(null);
      if (done) {
        this.toaster.show(next === 'ACTIVE' ? this.text().enabled : this.text().disabled);
      }
      this.store.resource.reload();
    }
  }
}
