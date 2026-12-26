import {
  ChangeDetectionStrategy,
  Component,
  computed,
  effect,
  inject,
  input,
  linkedSignal,
} from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import {
  AbstractControl,
  FormControl,
  FormGroup,
  ReactiveFormsModule,
  ValidatorFn,
  Validators,
} from '@angular/forms';
import { SessionStore } from '@alvorpay/authentication';
import {
  Alert,
  Badge,
  Button,
  Card,
  Dialog,
  Field,
  Input,
  Skeleton,
  TextArea,
  Toaster,
  Tone,
} from '@alvorpay/design-system/components';
import { IconName } from '@alvorpay/design-system/icons';
import { PAYMENT_METHOD_NAMES } from '@alvorpay/payments';
import { I18n } from '@alvorpay/shared/services';
import { Action, ErrorState } from '@alvorpay/shared/ui';
import { Business, BusinessProfile, VerificationStatus } from '../../business/business';
import { BusinessGateway } from '../../business/business-gateway';
import { BUSINESS_TEXTS } from './texts';

const VERIFICATION_LOOKS: Readonly<Record<VerificationStatus, { tone: Tone; icon: IconName }>> = {
  NOT_SUBMITTED: { tone: 'neutral', icon: 'waiting' },
  SUBMITTED: { tone: 'info', icon: 'waiting' },
  VERIFIED: { tone: 'success', icon: 'success' },
  REJECTED: { tone: 'danger', icon: 'error' },
};

function secureAddress({ value }: AbstractControl<string>): { url: true } | null {
  const text = value.trim();
  return !text || (URL.canParse(text) && new URL(text).protocol === 'https:')
    ? null
    : { url: true };
}

const text = (...validators: ValidatorFn[]) =>
  new FormControl('', { nonNullable: true, validators });

/** The details of the merchant, and its verification by Alvor. */
@Component({
  selector: 'mc-business-settings',
  imports: [
    Alert,
    Badge,
    Button,
    Card,
    Dialog,
    ErrorState,
    Field,
    Input,
    ReactiveFormsModule,
    Skeleton,
    TextArea,
  ],
  templateUrl: './business-settings.html',
  styleUrl: './business-settings.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class BusinessSettings {
  readonly merchantId = input.required<string>();
  private readonly gateway = inject(BusinessGateway);
  private readonly session = inject(SessionStore);
  private readonly toaster = inject(Toaster);
  protected readonly text = inject(I18n).texts(BUSINESS_TEXTS);
  protected readonly looks = VERIFICATION_LOOKS;
  protected readonly canWrite = computed(() => this.session.can('merchant:write'));

  protected readonly resource = rxResource({
    params: () => this.merchantId(),
    stream: ({ params }) => this.gateway.get(params),
  });
  protected readonly business = computed(() =>
    this.resource.hasValue() ? this.resource.value() : null,
  );
  protected readonly facts = computed(() => {
    const profile = this.business()?.profile;
    const names = this.text().fields;
    return profile
      ? (Object.keys(names) as (keyof BusinessProfile)[]).map((key) => ({
          key,
          name: names[key],
          value: profile[key],
        }))
      : [];
  });
  protected readonly methods = computed(() => {
    const names: Readonly<Record<string, string>> = PAYMENT_METHOD_NAMES;
    return this.business()
      ?.paymentMethods.map((method) => names[method] ?? method)
      .join(', ');
  });
  /** These say who receives the money, so they are fixed once Alvor checks them. */
  protected readonly locked = computed(() => {
    const verification = this.business()?.verification;
    return verification === 'SUBMITTED' || verification === 'VERIFIED';
  });
  protected readonly canRequest = computed(() => this.canWrite() && !this.locked());

  protected readonly form = new FormGroup({
    name: text(Validators.required, Validators.pattern(/\S/), Validators.maxLength(200)),
    legalName: text(Validators.maxLength(200)),
    taxNumber: text(Validators.pattern(/^\s*[0-9]{9}\s*$/)),
    address: text(Validators.maxLength(500)),
    website: text(Validators.maxLength(500), secureAddress),
    contactName: text(Validators.maxLength(200)),
    contactEmail: text(Validators.maxLength(254), Validators.email),
    contactPhone: text(Validators.pattern(/^\s*[0-9]{8,15}\s*$/)),
  });
  protected readonly action = new Action(this.merchantId);
  protected readonly editing = linkedSignal({ source: this.merchantId, computation: () => false });

  constructor() {
    effect(() => {
      const { legalName, taxNumber } = this.form.controls;
      if (this.locked()) {
        legalName.disable();
        taxNumber.disable();
      } else {
        legalName.enable();
        taxNumber.enable();
      }
    });
  }

  protected edit({ name, profile }: Business): void {
    this.action.clear();
    this.form.reset({
      name,
      ...(Object.fromEntries(
        Object.entries(profile).map(([key, value]) => [key, value ?? '']),
      ) as Record<keyof BusinessProfile, string>),
    });
    this.editing.set(true);
  }

  protected fieldError(name: keyof BusinessSettings['form']['controls']): string | null {
    const control = this.form.controls[name];
    return control.touched && control.invalid ? this.text().errors[name] : null;
  }

  protected async save(): Promise<void> {
    this.form.markAllAsTouched();
    if (this.form.invalid) {
      return;
    }
    const { name, ...profile } = this.form.getRawValue();
    const clean = Object.fromEntries(
      Object.entries(profile).map(([key, value]) => [key, value.trim() || null]),
    ) as unknown as BusinessProfile;
    const change = { name: name.trim(), ...clean };
    if (await this.action.run(this.gateway.update(this.merchantId(), change))) {
      this.editing.set(false);
      this.toaster.show(this.text().saved);
      this.resource.reload();
      await this.session.refresh();
    }
  }

  protected async requestVerification(): Promise<void> {
    if (await this.action.run(this.gateway.requestVerification(this.merchantId()))) {
      this.toaster.show(this.text().requested);
      this.resource.reload();
    }
  }
}
