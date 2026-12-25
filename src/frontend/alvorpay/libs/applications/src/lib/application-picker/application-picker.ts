import { ChangeDetectionStrategy, Component, computed, inject } from '@angular/core';
import { Card, EmptyState, Field, Select, Skeleton } from '@alvorpay/design-system/components';
import { I18n, defineTranslations } from '@alvorpay/shared/services';
import { ErrorState } from '@alvorpay/shared/ui';
import { ApplicationStore } from '../application-store';

const TEXTS = defineTranslations({
  pt: {
    label: 'Aplicação',
    none: 'Ainda não há aplicações',
    noneDescription: 'Uma aplicação representa um sistema seu que usa a API, como uma loja online.',
  },
  en: {
    label: 'Application',
    none: 'No applications yet',
    noneDescription: 'An application is one of your systems that uses the API, such as a web shop.',
  },
});

/** Chooses the application of a page, or explains why there is none. Without one, show nothing else. */
@Component({
  selector: 'apl-application-picker',
  imports: [Card, EmptyState, ErrorState, Field, Select, Skeleton],
  templateUrl: './application-picker.html',
  styleUrl: './application-picker.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ApplicationPicker {
  protected readonly store = inject(ApplicationStore);
  protected readonly text = inject(I18n).texts(TEXTS);
  protected readonly options = computed(() =>
    this.store.applications().map(({ id, name }) => ({ value: id, label: name })),
  );
}
