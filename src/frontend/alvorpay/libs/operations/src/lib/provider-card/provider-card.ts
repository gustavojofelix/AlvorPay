import {
  ChangeDetectionStrategy,
  Component,
  computed,
  inject,
  input,
  output,
  signal,
} from '@angular/core';
import {
  CAPABILITIES,
  MAX_AVAILABILITY_NOTE_LENGTH,
  MOCK_PROVIDER,
  NOT_IMPLEMENTED,
  NoteDialog,
  PaymentProvider,
  ProvidersGateway,
  SIMULATION_ONLY,
  StatusBadge,
} from '@alvorpay/administration';
import { SessionStore } from '@alvorpay/authentication';
import {
  Alert,
  Badge,
  Button,
  Card,
  ConfirmDialog,
  Toaster,
} from '@alvorpay/design-system/components';
import { PAYMENT_METHOD_NAMES, PaymentMethod } from '@alvorpay/payments';
import { Formatter, I18n } from '@alvorpay/shared/services';
import { Action } from '@alvorpay/shared/ui';
import { PROVIDER_CARD_TEXTS } from './texts';

/** What is known about one provider. It must never look ready when it is not. */
@Component({
  selector: 'op-provider-card',
  imports: [Alert, Badge, Button, Card, ConfirmDialog, NoteDialog, StatusBadge],
  templateUrl: './provider-card.html',
  styleUrl: './provider-card.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ProviderCard {
  readonly provider = input.required<PaymentProvider>();
  readonly changed = output<void>();
  private readonly gateway = inject(ProvidersGateway);
  private readonly session = inject(SessionStore);
  private readonly toaster = inject(Toaster);
  protected readonly format = inject(Formatter);
  protected readonly text = inject(I18n).texts(PROVIDER_CARD_TEXTS);
  protected readonly maxNoteLength = MAX_AVAILABILITY_NOTE_LENGTH;
  protected readonly change = new Action(() => this.provider().code);
  protected readonly turningOff = signal(false);
  protected readonly turningOn = signal(false);
  protected readonly canChange = computed(() => this.session.can('platform:providers:write'));
  protected readonly isSimulated = computed(
    () => this.provider().readiness === SIMULATION_ONLY || this.provider().code === MOCK_PROVIDER,
  );

  protected readonly readiness = computed(() => {
    const { readiness } = this.provider();
    const text = this.text();
    if (this.isSimulated()) {
      return { tone: 'warning', icon: 'demonstration', label: text.simulated } as const;
    }
    return readiness === NOT_IMPLEMENTED
      ? ({ tone: 'neutral', icon: 'planned', label: text.notImplemented } as const)
      : ({ tone: 'neutral', icon: 'info', label: readiness } as const);
  });
  protected readonly acceptance = computed(() => {
    const { isConfigured, isEnabled } = this.provider();
    const text = this.text();
    if (!isConfigured) {
      return text.unavailable;
    }
    return !isEnabled ? text.refuses : this.isSimulated() ? text.acceptsSimulated : text.accepts;
  });
  protected readonly capabilities = computed(() => {
    const { capabilities } = this.provider();
    const text = this.text();
    if (!capabilities) {
      return text.noCapabilities;
    }
    const names = CAPABILITIES.filter((name) => capabilities[name]);
    return names.map((name) => text.capabilityNames[name]).join(', ') || text.none;
  });

  protected namesOf(methods: readonly PaymentMethod[]): string {
    return methods.map((method) => PAYMENT_METHOD_NAMES[method]).join(', ') || this.text().none;
  }

  protected start(): void {
    this.change.clear();
    (this.provider().isEnabled ? this.turningOff : this.turningOn).set(true);
  }

  protected async set(enabled: boolean, note: string | null): Promise<void> {
    const { code } = this.provider();
    if (await this.change.run(this.gateway.changeAvailability(code, enabled, note))) {
      this.turningOff.set(false);
      this.turningOn.set(false);
      this.toaster.show(enabled ? this.text().wasTurnedOn : this.text().wasTurnedOff);
      this.changed.emit();
    }
  }
}
