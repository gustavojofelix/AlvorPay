import {
  ChangeDetectionStrategy,
  Component,
  computed,
  inject,
  output,
  signal,
} from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import {
  MAX_NAME_LENGTH,
  ROLE_NAMES,
  STAFF_ROLES,
  StaffRole,
  UsersGateway,
} from '@alvorpay/administration';
import {
  Alert,
  Button,
  Dialog,
  Field,
  Input,
  Select,
  Toaster,
} from '@alvorpay/design-system/components';
import { I18n, defineTranslations } from '@alvorpay/shared/services';
import { Action } from '@alvorpay/shared/ui';

const TEXTS = defineTranslations({
  pt: {
    invite: 'Convidar pessoa',
    title: 'Convidar para a equipa',
    explanation:
      'A pessoa recebe um email para escolher a palavra-passe, e depois configura uma aplicação de autenticação.',
    name: 'Nome',
    nameError: 'Escreva o nome.',
    email: 'Email',
    emailError: 'Escreva um email válido.',
    role: 'Função',
    chooseRole: 'Escolha uma função',
    roleError: 'Escolha uma função.',
    send: 'Enviar convite',
    sent: 'Convite registado. O email segue dentro de momentos.',
  },
  en: {
    invite: 'Invite person',
    title: 'Invite to the team',
    explanation:
      'The person receives an email to choose a password, and then sets up an authenticator app.',
    name: 'Name',
    nameError: 'Write the name.',
    email: 'Email',
    emailError: 'Write a valid email.',
    role: 'Role',
    chooseRole: 'Choose a role',
    roleError: 'Choose a role.',
    send: 'Send invitation',
    sent: 'Invitation recorded. The email leaves in a moment.',
  },
});

@Component({
  selector: 'op-staff-invitation',
  imports: [Alert, Button, Dialog, Field, Input, ReactiveFormsModule, Select],
  templateUrl: './staff-invitation.html',
  styleUrl: './staff-invitation.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class StaffInvitation {
  readonly invited = output<void>();
  private readonly gateway = inject(UsersGateway);
  private readonly toaster = inject(Toaster);
  private readonly i18n = inject(I18n);
  private readonly roleNames = this.i18n.texts(ROLE_NAMES);
  protected readonly text = this.i18n.texts(TEXTS);
  protected readonly formId = 'op-staff-invitation';
  protected readonly open = signal(false);
  protected readonly inviting = new Action();
  protected readonly roles = computed(() =>
    STAFF_ROLES.map((role) => ({ value: role, label: this.roleNames().STAFF[role] })),
  );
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
    role: new FormControl<StaffRole | ''>('', {
      nonNullable: true,
      validators: Validators.required,
    }),
  });

  protected errorOf(name: 'name' | 'email' | 'role'): string | null {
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
    const { name, email, role } = this.form.getRawValue();
    if (this.form.invalid || role === '') {
      return;
    }
    const person = { name: name.trim(), email: email.trim(), role };
    if (await this.inviting.run(this.gateway.inviteStaff(person))) {
      this.open.set(false);
      this.toaster.show(this.text().sent);
      this.invited.emit();
    }
  }
}
