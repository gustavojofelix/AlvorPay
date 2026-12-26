import {
  ChangeDetectionStrategy,
  Component,
  computed,
  inject,
  input,
  linkedSignal,
  output,
  signal,
} from '@angular/core';
import { Observable } from 'rxjs';
import {
  PortalAccount,
  ROLE_NAMES,
  STAFF_ROLES,
  StaffRole,
  UsersGateway,
} from '@alvorpay/administration';
import {
  Alert,
  Button,
  ConfirmDialog,
  Dialog,
  Field,
  Select,
  Toaster,
} from '@alvorpay/design-system/components';
import { I18n } from '@alvorpay/shared/services';
import { Action } from '@alvorpay/shared/ui';
import { USER_ACTIONS_TEXTS } from './texts';

type Change = 'role' | 'enable' | 'disable' | 'second-factor';

interface Question {
  readonly heading: string;
  readonly lines: readonly string[];
  readonly confirmLabel: string;
  readonly destructive: boolean;
}

/** What an administrator can do with the account of somebody else. Every change is confirmed. */
@Component({
  selector: 'op-user-actions',
  imports: [Alert, Button, ConfirmDialog, Dialog, Field, Select],
  templateUrl: './user-actions.html',
  styleUrl: './user-actions.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class UserActions {
  readonly account = input.required<PortalAccount>();
  readonly closed = output<void>();
  readonly changed = output<void>();
  private readonly gateway = inject(UsersGateway);
  private readonly toaster = inject(Toaster);
  private readonly i18n = inject(I18n);
  private readonly roleNames = this.i18n.texts(ROLE_NAMES);
  protected readonly text = this.i18n.texts(USER_ACTIONS_TEXTS);
  protected readonly step = signal<'choose' | Change>('choose');
  /** Empty for someone who leaves the team. */
  protected readonly role = linkedSignal<StaffRole | ''>(() => this.account().staffRole ?? '');
  protected readonly changing = new Action(() => this.account().id);
  protected readonly roles = computed(() => [
    ...STAFF_ROLES.map((role) => ({ value: role, label: this.roleNames().STAFF[role] })),
    { value: '', label: this.text().noRole },
  ]);

  protected readonly question = computed<Question | null>(() => {
    const step = this.step();
    const text = this.text();
    const { name } = this.account();
    switch (step) {
      case 'choose':
        return null;
      case 'role': {
        const role = this.role();
        return {
          heading: text.confirmRole(name),
          lines: role
            ? [text.newRole(this.roleNames().STAFF[role]), text.roleWarning]
            : [text.removeWarning],
          confirmLabel: text.changeRole,
          destructive: !role,
        };
      }
      case 'disable':
        return {
          heading: text.confirmDisable(name),
          lines: [text.disableWarning],
          confirmLabel: text.disable,
          destructive: true,
        };
      case 'enable':
        return {
          heading: text.confirmEnable(name),
          lines: [text.enableWarning],
          confirmLabel: text.enable,
          destructive: false,
        };
      case 'second-factor':
        return {
          heading: text.confirmReset(name),
          lines: [text.resetWarning],
          confirmLabel: text.resetSecondFactor,
          destructive: true,
        };
    }
  });

  protected chooseRole(role: string): void {
    this.role.set(STAFF_ROLES.find((known) => known === role) ?? '');
  }

  protected ask(change: Change): void {
    this.step.set(change);
  }

  /** The dialog also closes when a question replaces it. */
  protected closeChoice(open: boolean): void {
    if (!open && this.step() === 'choose') {
      this.closed.emit();
    }
  }

  protected async change(): Promise<void> {
    const step = this.step();
    if (step !== 'choose' && (await this.changing.run(this.request(step)))) {
      this.toaster.show(this.text().done);
      this.changed.emit();
    }
  }

  private request(change: Change): Observable<void> {
    const { id } = this.account();
    switch (change) {
      case 'role':
        return this.gateway.changeStaffRole(id, this.role() || null);
      case 'enable':
        return this.gateway.changeUserStatus(id, 'ACTIVE');
      case 'disable':
        return this.gateway.changeUserStatus(id, 'DISABLED');
      case 'second-factor':
        return this.gateway.resetSecondFactor(id);
    }
  }
}
