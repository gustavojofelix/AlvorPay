import { DocumentationPage } from '../article';

export const AUTHENTICATION: DocumentationPage = {
  path: '/docs/authentication',
  article: {
    pt: {
      title: 'Autenticação',
      lead: 'Cada pedido leva a chave de API da sua aplicação. A chave diz ao AlvorPay quem está a pedir.',
      sections: [
        {
          id: 'send',
          heading: 'Enviar a chave',
          blocks: [
            { kind: 'text', text: 'Envie a chave no cabeçalho `Authorization`, sempre por HTTPS.' },
            { kind: 'code', label: 'Cabeçalho', code: 'Authorization: Bearer {key}' },
            {
              kind: 'text',
              text: 'Uma chave que falta, está errada ou foi revogada recebe sempre a mesma resposta 401.',
            },
          ],
        },
        {
          id: 'format',
          heading: 'Formato',
          blocks: [
            {
              kind: 'code',
              label: 'Formato da chave',
              code: 'alvp_{sandbox|live}_{key ID}_{secret}',
            },
            {
              kind: 'list',
              items: [
                '`sandbox` ou `live` é o ambiente. Uma chave funciona num só ambiente.',
                'O ID identifica a chave e pode ser mostrado.',
                'O segredo só aparece quando a chave é criada. O AlvorPay guarda apenas o seu hash, por isso ninguém o pode recuperar.',
              ],
            },
          ],
        },
        {
          id: 'keep',
          heading: 'Guardar a chave',
          blocks: [
            {
              kind: 'list',
              items: [
                'Use a chave apenas no seu servidor. Nunca a coloque numa página web ou numa aplicação móvel, onde qualquer pessoa a pode ler.',
                'Guarde-a num gestor de segredos, e não no código-fonte.',
                'Não a escreva nos registos da sua aplicação.',
              ],
            },
            {
              kind: 'note',
              tone: 'warning',
              text: 'Se uma chave ficar exposta, revogue-a de imediato. A revogação tem efeito no pedido seguinte.',
            },
          ],
        },
        {
          id: 'replace',
          heading: 'Substituir uma chave',
          blocks: [
            {
              kind: 'text',
              text: 'Uma aplicação pode ter duas chaves ativas, para poder mudar sem interrupção.',
            },
            {
              kind: 'steps',
              items: [
                'Crie uma segunda chave na página de [chaves de API](/api-keys).',
                'Passe a usar a nova chave na sua aplicação.',
                'Revogue a antiga.',
              ],
            },
            {
              kind: 'text',
              text: 'Cada chave tem as permissões que escolher ao criá-la. Um pedido sem a permissão necessária recebe a resposta 403.',
            },
          ],
        },
        {
          id: 'isolation',
          heading: 'O que uma chave alcança',
          blocks: [
            {
              kind: 'text',
              text: 'Uma aplicação vê apenas os seus próprios pagamentos, mesmo dentro da mesma empresa. Um pagamento de outra aplicação recebe a resposta 404.',
            },
            {
              kind: 'text',
              text: 'Se a empresa estiver suspensa, as suas chaves ainda podem ler, mas não criar pagamentos.',
            },
          ],
        },
      ],
    },
    en: {
      title: 'Authentication',
      lead: 'Every request carries the API key of your application. The key tells AlvorPay who is asking.',
      sections: [
        {
          id: 'send',
          heading: 'Sending the key',
          blocks: [
            {
              kind: 'text',
              text: 'Send the key in the `Authorization` header, always over HTTPS.',
            },
            { kind: 'code', label: 'Header', code: 'Authorization: Bearer {key}' },
            {
              kind: 'text',
              text: 'A key that is missing, wrong or revoked always gets the same 401 answer.',
            },
          ],
        },
        {
          id: 'format',
          heading: 'Format',
          blocks: [
            {
              kind: 'code',
              label: 'Format of the key',
              code: 'alvp_{sandbox|live}_{key ID}_{secret}',
            },
            {
              kind: 'list',
              items: [
                '`sandbox` or `live` is the environment. A key works in one environment only.',
                'The ID identifies the key and is safe to show.',
                'The secret appears only when the key is created. AlvorPay stores just its hash, so nobody can recover it.',
              ],
            },
          ],
        },
        {
          id: 'keep',
          heading: 'Keeping the key safe',
          blocks: [
            {
              kind: 'list',
              items: [
                'Use the key on your server only. Never put it in a web page or a mobile app, where anyone can read it.',
                'Keep it in a secrets manager, not in source code.',
                'Do not write it to the logs of your application.',
              ],
            },
            {
              kind: 'note',
              tone: 'warning',
              text: 'If a key is exposed, revoke it at once. This takes effect on the next request.',
            },
          ],
        },
        {
          id: 'replace',
          heading: 'Replacing a key',
          blocks: [
            {
              kind: 'text',
              text: 'An application can have two active keys, so that you can change without interruption.',
            },
            {
              kind: 'steps',
              items: [
                'Create a second key on the [API keys](/api-keys) page.',
                'Start using the new key in your application.',
                'Revoke the old one.',
              ],
            },
            {
              kind: 'text',
              text: 'Each key has the permissions that you choose when you create it. A request without the needed permission gets a 403 answer.',
            },
          ],
        },
        {
          id: 'isolation',
          heading: 'What a key can reach',
          blocks: [
            {
              kind: 'text',
              text: 'An application sees only its own payments, even within one business. A payment of another application gets a 404 answer.',
            },
            {
              kind: 'text',
              text: 'If the business is suspended, its keys can still read, but not create payments.',
            },
          ],
        },
      ],
    },
  },
};
