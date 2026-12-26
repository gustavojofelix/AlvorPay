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
import { rxResource } from '@angular/core/rxjs-interop';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { Button, Dialog, SearchInput, Skeleton } from '@alvorpay/design-system/components';
import { I18n, defineTranslations } from '@alvorpay/shared/services';
import { ErrorState } from '@alvorpay/shared/ui';
import { MerchantAdministrationGateway } from '../merchants/merchant-administration-gateway';

const TEXTS = defineTranslations({
  pt: {
    merchant: 'Comerciante',
    title: 'Escolher comerciante',
    searchLabel: 'Nome do comerciante',
    search: 'Pesquisar',
    all: 'Todos os comerciantes',
    everyone: 'Todos',
    nobody: 'Escolher',
    none: 'Nenhum comerciante com este nome',
    more: 'Há mais. Escreva parte do nome para os encontrar.',
  },
  en: {
    merchant: 'Merchant',
    title: 'Choose a merchant',
    searchLabel: 'Merchant name',
    search: 'Search',
    all: 'Every merchant',
    everyone: 'All',
    nobody: 'Choose',
    none: 'No merchant has this name',
    more: 'There are more. Write part of the name to find them.',
  },
});

const SHOWN = 8;

/** Chooses one of the merchants, which can be too many for a list. */
@Component({
  selector: 'adm-merchant-picker',
  imports: [Button, Dialog, ErrorState, ReactiveFormsModule, SearchInput, Skeleton],
  templateUrl: './merchant-picker.html',
  styleUrl: './merchant-picker.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class MerchantPicker {
  readonly merchantId = input<string | null | undefined>();
  /** For a filter, where no merchant means every one. */
  readonly clearable = input(false, { transform: booleanAttribute });
  /** The ID, or null for every merchant. */
  readonly chosen = output<string | null>();
  private readonly gateway = inject(MerchantAdministrationGateway);
  protected readonly text = inject(I18n).texts(TEXTS);
  protected readonly open = signal(false);
  protected readonly search = new FormControl('', { nonNullable: true });
  private readonly name = signal('');

  private readonly current = rxResource({
    params: () => this.merchantId() || undefined,
    stream: ({ params }) => this.gateway.merchant(params),
  });
  protected readonly found = rxResource({
    params: () => (this.open() ? { name: this.name(), limit: SHOWN } : undefined),
    stream: ({ params }) => this.gateway.merchants(params),
  });
  protected readonly label = computed(() => this.text().merchant);
  protected readonly chosenName = computed(() => {
    const id = this.merchantId();
    if (!id) {
      return this.clearable() ? this.text().everyone : this.text().nobody;
    }
    return this.current.hasValue() ? this.current.value().name : id;
  });
  protected readonly buttonLabel = computed(() => `${this.label()}: ${this.chosenName()}`);

  protected start(): void {
    this.search.reset();
    this.name.set('');
    this.open.set(true);
  }

  protected find(): void {
    this.name.set(this.search.value.trim());
  }

  protected choose(merchant: { readonly id: string } | null): void {
    this.open.set(false);
    this.chosen.emit(merchant?.id ?? null);
  }
}
