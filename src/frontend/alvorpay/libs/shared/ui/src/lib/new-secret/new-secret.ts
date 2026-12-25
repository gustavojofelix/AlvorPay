import { ChangeDetectionStrategy, Component, inject, input, output } from '@angular/core';
import { Alert, Button, CodeBlock, Dialog } from '@alvorpay/design-system/components';
import { I18n, defineTranslations } from '@alvorpay/shared/services';

const TEXTS = defineTranslations({
  pt: {
    once: 'Copie este valor agora. Depois de fechar esta janela, ninguém o pode voltar a ver.',
    keepSafe:
      'Guarde este valor num gestor de segredos do seu servidor. Nunca o coloque numa página web, numa aplicação móvel ou no código-fonte.',
    done: 'Já guardei o valor',
  },
  en: {
    once: 'Copy it now. After you close this window, nobody can see it again.',
    keepSafe:
      'Keep it in a secrets manager on your server. Never put it in a web page, a mobile app or source code.',
    done: 'I have stored it',
  },
});

/** Shows a new API key or signing secret once. The caller must forget the secret when it closes. */
@Component({
  selector: 'sh-new-secret',
  imports: [Alert, Button, CodeBlock, Dialog],
  templateUrl: './new-secret.html',
  styleUrl: './new-secret.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class NewSecret {
  readonly heading = input.required<string>();
  /** Names the value, such as "Chave de API". */
  readonly label = input.required<string>();
  /** The dialog is open while there is one. */
  readonly secret = input.required<string | null>();
  readonly closed = output<void>();
  protected readonly text = inject(I18n).texts(TEXTS);
}
