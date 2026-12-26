import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';
import { MerchantProfile } from '@alvorpay/administration';
import { Card } from '@alvorpay/design-system/components';
import { I18n, defineTranslations } from '@alvorpay/shared/services';

const TEXTS = defineTranslations({
  pt: {
    title: 'Dados da empresa',
    description: 'Preenchidos pelo comerciante. A equipa só os pode ler.',
    legalName: 'Nome legal',
    taxNumber: 'NUIT',
    address: 'Morada',
    website: 'Site',
    contactName: 'Pessoa de contacto',
    contactEmail: 'Email de contacto',
    contactPhone: 'Telefone de contacto',
    missing: 'Por preencher',
    incomplete: 'Faltam dados para o comerciante poder pedir a verificação.',
  },
  en: {
    title: 'Business details',
    description: 'Filled in by the merchant. Staff can only read them.',
    legalName: 'Legal name',
    taxNumber: 'Tax number (NUIT)',
    address: 'Address',
    website: 'Website',
    contactName: 'Contact person',
    contactEmail: 'Contact email',
    contactPhone: 'Contact phone',
    missing: 'Not filled in',
    incomplete: 'Details are missing before the merchant can ask for verification.',
  },
});

const FIELDS = [
  'legalName',
  'taxNumber',
  'address',
  'website',
  'contactName',
  'contactEmail',
  'contactPhone',
] as const;

/** What the merchant says about itself. Nothing here is a link, because nobody checked it. */
@Component({
  selector: 'mm-merchant-profile',
  imports: [Card],
  templateUrl: './merchant-profile.html',
  styleUrl: './merchant-profile.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class MerchantProfileCard {
  readonly profile = input.required<MerchantProfile>();
  protected readonly text = inject(I18n).texts(TEXTS);
  protected readonly fields = computed(() =>
    FIELDS.map((name) => ({ label: this.text()[name], value: this.profile()[name] })),
  );
}
