import { ChangeDetectionStrategy, Component, computed, inject } from '@angular/core';
import { Icon } from '@alvorpay/design-system/icons';
import { APP_CONFIG, I18n, Simulation, defineTranslations } from '@alvorpay/shared/services';

const TEXTS = defineTranslations({
  pt: {
    demonstration: 'Demonstração: os dados são fictícios e não há pagamentos reais.',
    simulation: 'Ambiente de testes: os pagamentos são simulados e não movimentam dinheiro.',
  },
  en: {
    demonstration: 'Demonstration: the data is invented and no payment is real.',
    simulation: 'Test environment: payments are simulated and move no money.',
  },
});

/** Says that data is invented or payments are simulated. It decides by itself whether to appear, so no page can forget it. */
@Component({
  selector: 'sh-demonstration-notice',
  imports: [Icon],
  templateUrl: './demonstration-notice.html',
  styleUrl: './demonstration-notice.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class DemonstrationNotice {
  private readonly demonstration = inject(APP_CONFIG).demonstration;
  private readonly simulation = inject(Simulation);
  private readonly text = inject(I18n).texts(TEXTS);
  protected readonly message = computed(() => {
    if (this.demonstration) {
      return this.text().demonstration;
    }
    return this.simulation.active() ? this.text().simulation : null;
  });
}
