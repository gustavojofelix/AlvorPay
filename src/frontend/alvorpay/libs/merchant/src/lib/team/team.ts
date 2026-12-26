import { ChangeDetectionStrategy, Component, computed, inject, linkedSignal } from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { SessionStore } from '@alvorpay/authentication';
import {
  Alert,
  Badge,
  Button,
  Card,
  Cell,
  ConfirmDialog,
  DataTable,
  Dialog,
  Field,
  Input,
  Select,
  TableColumn,
  Toaster,
} from '@alvorpay/design-system/components';
import { PageContainer, PageHeader } from '@alvorpay/design-system/layouts';
import { Formatter, I18n, usePageTitle } from '@alvorpay/shared/services';
import { Action, ErrorState } from '@alvorpay/shared/ui';
import { MEMBER_ROLES, Member, MemberRole, ROLE_NAMES } from './member';
import { TeamGateway } from './team-gateway';
import { TEAM_TEXTS } from './texts';

/** The people who can act for the merchant, and what each may do. */
@Component({
  selector: 'mc-team-page',
  imports: [
    Alert,
    Badge,
    Button,
    Card,
    Cell,
    ConfirmDialog,
    DataTable,
    Dialog,
    ErrorState,
    Field,
    Input,
    PageContainer,
    PageHeader,
    ReactiveFormsModule,
    Select,
  ],
  templateUrl: './team.html',
  styleUrl: './team.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class TeamPage {
  private readonly gateway = inject(TeamGateway);
  private readonly session = inject(SessionStore);
  private readonly toaster = inject(Toaster);
  private readonly i18n = inject(I18n);
  private readonly merchantId = computed(() => this.session.merchant()?.id);
  protected readonly format = inject(Formatter);
  protected readonly text = this.i18n.texts(TEAM_TEXTS);
  protected readonly roleNames = this.i18n.texts(ROLE_NAMES);
  protected readonly allRoles = MEMBER_ROLES;
  protected readonly canWrite = computed(() => this.session.can('members:write'));
  private readonly isOwner = computed(() => this.session.merchant()?.role === 'OWNER');

  protected readonly members = rxResource({
    params: () => this.merchantId(),
    stream: ({ params }) => this.gateway.members(params),
  });
  protected readonly rows = computed(() => (this.members.hasValue() ? this.members.value() : []));
  protected readonly loading = computed(() => this.members.isLoading() && !this.members.hasValue());
  protected readonly roles = computed(() =>
    MEMBER_ROLES.filter((role) => role !== 'OWNER' || this.isOwner()).map((role) => ({
      value: role,
      label: this.roleNames()[role],
    })),
  );
  protected readonly columns = computed<readonly TableColumn[]>(() => {
    const text = this.text();
    return [
      { key: 'name', heading: text.name },
      { key: 'role', heading: text.role },
      { key: 'status', heading: text.status },
      { key: 'addedAt', heading: text.addedAt },
      ...(this.canWrite() ? [{ key: 'actions', heading: text.actions }] : []),
    ];
  });

  protected readonly form = new FormGroup({
    name: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.pattern(/\S/), Validators.maxLength(200)],
    }),
    email: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.email],
    }),
    role: new FormControl<string>('VIEWER', { nonNullable: true }),
  });
  protected readonly newRole = new FormControl<string>('VIEWER', { nonNullable: true });

  // These belong to one merchant, and must not outlive a change of it.
  protected readonly action = new Action(this.merchantId);
  protected readonly inviting = linkedSignal({ source: this.merchantId, computation: () => false });
  protected readonly changing = linkedSignal({
    source: this.merchantId,
    computation: (): Member | null => null,
  });
  protected readonly removing = linkedSignal({
    source: this.merchantId,
    computation: (): Member | null => null,
  });

  constructor() {
    usePageTitle(() => this.text().title);
  }

  /** The server refuses it to everyone else. */
  protected mayChange(member: Member): boolean {
    return member.role !== 'OWNER' || this.isOwner();
  }

  protected startInvitation(): void {
    this.action.clear();
    this.form.reset();
    this.inviting.set(true);
  }

  protected startChange(member: Member): void {
    this.action.clear();
    this.newRole.setValue(member.role);
    this.changing.set(member);
  }

  protected async invite(): Promise<void> {
    this.form.markAllAsTouched();
    const merchantId = this.merchantId();
    if (this.form.invalid || !merchantId) {
      return;
    }
    const { name, email, role } = this.form.getRawValue();
    const invitation = { name: name.trim(), email: email.trim(), role: role as MemberRole };
    if (await this.action.run(this.gateway.invite(merchantId, invitation))) {
      this.inviting.set(false);
      this.toaster.show(this.text().invited(invitation.email));
      this.members.reload();
    }
  }

  protected async changeRole(member: Member): Promise<void> {
    const merchantId = this.merchantId();
    const role = this.newRole.value as MemberRole;
    if (
      merchantId &&
      (await this.action.run(this.gateway.changeRole(merchantId, member.id, role)))
    ) {
      this.changing.set(null);
      this.toaster.show(this.text().changed);
      await this.reload(member);
    }
  }

  protected async remove(member: Member): Promise<void> {
    const merchantId = this.merchantId();
    if (merchantId) {
      const done = await this.action.run(this.gateway.remove(merchantId, member.id));
      this.removing.set(null);
      if (done) {
        this.toaster.show(this.text().removed);
        await this.reload(member);
      }
    }
  }

  /** Someone who changed their own access sees the portal of their new role at once. */
  private async reload(changed: Member): Promise<void> {
    if (changed.id === this.session.user()?.id) {
      await this.session.refresh();
    }
    this.members.reload();
  }
}
