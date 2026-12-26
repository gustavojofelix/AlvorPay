import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import {
  AuthenticationGateway,
  MINIMUM_PASSWORD_LENGTH,
  SessionStore,
} from '@alvorpay/authentication';
import {
  Alert,
  Badge,
  Button,
  Card,
  Dialog,
  Field,
  Input,
  PasswordInput,
  Toaster,
} from '@alvorpay/design-system/components';
import { I18n } from '@alvorpay/shared/services';
import { Action } from '@alvorpay/shared/ui';
import { ACCOUNT_TEXTS } from './texts';

/** The person who is signed in: name, email and password. */
@Component({
  selector: 'mc-account-settings',
  imports: [Alert, Badge, Button, Card, Dialog, Field, Input, PasswordInput, ReactiveFormsModule],
  templateUrl: './account-settings.html',
  styleUrl: './account-settings.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AccountSettings {
  private readonly gateway = inject(AuthenticationGateway);
  private readonly toaster = inject(Toaster);
  protected readonly session = inject(SessionStore);
  protected readonly text = inject(I18n).texts(ACCOUNT_TEXTS);
  protected readonly passwordLength = MINIMUM_PASSWORD_LENGTH;

  protected readonly renaming = signal(false);
  protected readonly changingPassword = signal(false);
  protected readonly verificationSent = signal(false);
  protected readonly nameAction = new Action();
  protected readonly passwordAction = new Action();
  protected readonly verification = new Action();

  protected readonly name = new FormControl('', {
    nonNullable: true,
    validators: [Validators.required, Validators.pattern(/\S/), Validators.maxLength(200)],
  });
  protected readonly passwords = new FormGroup({
    current: new FormControl('', { nonNullable: true, validators: Validators.required }),
    replacement: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.minLength(MINIMUM_PASSWORD_LENGTH)],
    }),
  });

  protected startRenaming(): void {
    this.nameAction.clear();
    this.name.reset(this.session.user()?.name ?? '');
    this.renaming.set(true);
  }

  protected async rename(): Promise<void> {
    this.name.markAsTouched();
    if (this.name.invalid) {
      return;
    }
    if (await this.nameAction.run(this.gateway.rename(this.name.value.trim()))) {
      this.renaming.set(false);
      this.toaster.show(this.text().renamed);
      await this.session.refresh();
    }
  }

  protected startPassword(): void {
    this.passwordAction.clear();
    this.passwords.reset();
    this.changingPassword.set(true);
  }

  /** Forgets both passwords when the dialog closes, however it closes. */
  protected closePassword(open: boolean): void {
    this.changingPassword.set(open);
    if (!open) {
      this.passwords.reset();
    }
  }

  protected async changePassword(): Promise<void> {
    this.passwords.markAllAsTouched();
    if (this.passwords.invalid) {
      return;
    }
    const { current, replacement } = this.passwords.getRawValue();
    if (await this.passwordAction.run(this.gateway.changePassword(current, replacement))) {
      this.closePassword(false);
      this.toaster.show(this.text().passwordChanged);
    }
  }

  protected async verifyEmail(): Promise<void> {
    if (await this.verification.run(this.gateway.requestEmailVerification())) {
      this.verificationSent.set(true);
    }
  }
}
