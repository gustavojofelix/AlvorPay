import { DocumentationPage } from '../article';
import { EVENT, TEST_SIGNATURE } from './snippets/answers';
import { CHECK_SIGNATURE } from './snippets/check-signature';

export const WEBHOOKS: DocumentationPage = {
  path: '/docs/webhooks',
  article: {
    pt: {
      title: 'Webhooks',
      lead: 'Quando um pagamento chega ao estado final, o AlvorPay envia um pedido assinado ao seu servidor.',
      sections: [
        {
          id: 'events',
          heading: 'Eventos',
          blocks: [
            {
              kind: 'table',
              caption: 'Tipos de evento',
              headings: ['Tipo', 'Significado'],
              rows: [
                ['`payment.succeeded`', 'O cliente pagou'],
                ['`payment.failed`', 'O cliente não foi cobrado'],
                ['`payment.expired`', 'O tempo terminou e o cliente não foi cobrado'],
                ['`payment.cancelled`', 'Cancelado antes de o cliente ser cobrado'],
                [
                  '`payment.created`, `payment.pending`, `payment.processing`',
                  'Opcionais. O pagamento avançou, ainda sem resultado',
                ],
                [
                  '`refund.created`, `refund.processing`',
                  'Opcionais. O reembolso foi pedido ou está em curso',
                ],
                ['`refund.succeeded`', 'Opcional. O cliente recebeu o dinheiro de volta'],
                ['`refund.failed`', 'Opcional. Nada foi devolvido'],
              ],
            },
            { kind: 'code', label: 'Corpo do pedido', code: EVENT },
            {
              kind: 'text',
              text: 'O conteúdo é curto de propósito. Leia o pagamento pela API para saber o valor e a referência. Num reembolso, `data` tem também o `refundId`. Ignore os tipos e campos que não conheça, porque podem surgir novos.',
            },
          ],
        },
        {
          id: 'register',
          heading: 'Registar o endereço',
          blocks: [
            {
              kind: 'text',
              text: 'Cada aplicação tem um endereço, que se regista na página de [webhooks](/webhooks). Recebe então um segredo que começa por `whsec_` e só aparece uma vez. Na mesma página pode mudar o endereço, escolher os eventos e pausar os envios.',
            },
            {
              kind: 'text',
              text: 'O endereço tem de usar https, com um certificado que os navegadores aceitem e um nome de domínio que leve à internet pública.',
            },
          ],
        },
        {
          id: 'signature',
          heading: 'Confirmar a assinatura',
          blocks: [
            {
              kind: 'table',
              caption: 'Cabeçalhos',
              headings: ['Cabeçalho', 'Conteúdo'],
              rows: [
                ['`AlvorPay-Event-Id`', 'ID do evento, igual em todas as tentativas'],
                ['`AlvorPay-Timestamp`', 'Hora Unix desta tentativa, em segundos'],
                ['`AlvorPay-Signature`', '`v1=` seguido da assinatura em hexadecimal minúsculo'],
              ],
            },
            {
              kind: 'text',
              text: 'A assinatura é o HMAC-SHA256 de `{timestamp}.{rawBody}`. A chave é o segredo completo, incluindo `whsec_`.',
            },
            {
              kind: 'steps',
              items: [
                'Calcule a assinatura sobre o corpo original, antes de o interpretar.',
                'Compare em tempo constante. Durante a substituição de um segredo, o cabeçalho traz dois valores separados por vírgula, e basta que um coincida.',
                'Recuse uma hora com mais de cinco minutos.',
                'Ignore um ID de evento que já tenha tratado.',
                'Responda com um estado 2xx em dez segundos. Deixe o trabalho demorado para depois.',
              ],
            },
            { kind: 'examples', examples: CHECK_SIGNATURE },
          ],
        },
        {
          id: 'test',
          heading: 'Testar o seu código',
          blocks: [
            {
              kind: 'text',
              text: 'Com o segredo `whsec_test`, este pedido tem uma assinatura correta. A hora é antiga, por isso use-a também como hora atual no teste.',
            },
            { kind: 'code', label: 'Pedido de exemplo', code: TEST_SIGNATURE },
          ],
        },
        {
          id: 'delivery',
          heading: 'Entrega',
          blocks: [
            {
              kind: 'list',
              items: [
                'Qualquer estado 2xx conta como entregue. Tudo o resto é uma falha, incluindo um redirecionamento.',
                'O AlvorPay repete depois de 10 segundos, 1, 5 e 15 minutos, e depois 1, 2, 4, 8 e 12 horas. Cada espera pode ser até 20% maior.',
                'Depois de dez falhas, deixa de tentar. O evento pode ser enviado de novo a partir da página de [webhooks](/webhooks).',
                'O mesmo evento pode chegar mais de uma vez, e os eventos podem chegar por qualquer ordem.',
              ],
            },
            {
              kind: 'note',
              tone: 'info',
              text: 'O AlvorPay guarda os primeiros 500 bytes de uma resposta sem sucesso. Não coloque dados pessoais nas páginas de erro.',
            },
            {
              kind: 'text',
              text: 'Se perder um evento, leia o pagamento. A API tem sempre o estado atual.',
            },
          ],
        },
        {
          id: 'replace',
          heading: 'Substituir um segredo',
          blocks: [
            {
              kind: 'steps',
              items: [
                'Crie um segundo segredo. A partir daí, os dois assinam todos os pedidos.',
                'Passe a usar o novo na sua aplicação.',
                'Revogue o antigo.',
              ],
            },
          ],
        },
      ],
    },
    en: {
      title: 'Webhooks',
      lead: 'When a payment reaches its final status, AlvorPay sends a signed request to your server.',
      sections: [
        {
          id: 'events',
          heading: 'Events',
          blocks: [
            {
              kind: 'table',
              caption: 'Event types',
              headings: ['Type', 'Meaning'],
              rows: [
                ['`payment.succeeded`', 'The customer paid'],
                ['`payment.failed`', 'The customer was not charged'],
                ['`payment.expired`', 'Time ran out and the customer was not charged'],
                ['`payment.cancelled`', 'Cancelled before the customer was charged'],
                [
                  '`payment.created`, `payment.pending`, `payment.processing`',
                  'Optional. The payment moved on, without a result yet',
                ],
                [
                  '`refund.created`, `refund.processing`',
                  'Optional. The refund was requested or is under way',
                ],
                ['`refund.succeeded`', 'Optional. The customer got the money back'],
                ['`refund.failed`', 'Optional. Nothing was given back'],
              ],
            },
            { kind: 'code', label: 'Request body', code: EVENT },
            {
              kind: 'text',
              text: 'The content is small on purpose. Read the payment through the API for its amount and reference. For a refund, `data` also has the `refundId`. Ignore types and fields that you do not know, because new ones can appear.',
            },
          ],
        },
        {
          id: 'register',
          heading: 'Registering the address',
          blocks: [
            {
              kind: 'text',
              text: 'Each application has one address, which you register on the [webhooks](/webhooks) page. You then get a secret that starts with `whsec_` and appears only once. On the same page you can change the address, choose the events and pause deliveries.',
            },
            {
              kind: 'text',
              text: 'The address must use https, with a certificate that browsers accept and a domain name that leads to the public internet.',
            },
          ],
        },
        {
          id: 'signature',
          heading: 'Checking the signature',
          blocks: [
            {
              kind: 'table',
              caption: 'Headers',
              headings: ['Header', 'Content'],
              rows: [
                ['`AlvorPay-Event-Id`', 'Event ID, the same in every attempt'],
                ['`AlvorPay-Timestamp`', 'Unix time of this attempt, in seconds'],
                [
                  '`AlvorPay-Signature`',
                  '`v1=` followed by the signature in lowercase hexadecimal',
                ],
              ],
            },
            {
              kind: 'text',
              text: 'The signature is the HMAC-SHA256 of `{timestamp}.{rawBody}`. The key is the whole secret, including `whsec_`.',
            },
            {
              kind: 'steps',
              items: [
                'Calculate the signature over the original body, before parsing it.',
                'Compare in constant time. While a secret is being replaced, the header has two values separated by a comma, and one match is enough.',
                'Refuse a time that is more than five minutes old.',
                'Ignore an event ID that you have already handled.',
                'Answer with a 2xx status within ten seconds. Do slow work afterwards.',
              ],
            },
            { kind: 'examples', examples: CHECK_SIGNATURE },
          ],
        },
        {
          id: 'test',
          heading: 'Testing your code',
          blocks: [
            {
              kind: 'text',
              text: 'With the secret `whsec_test`, this request has a correct signature. Its time is in the past, so use it as the current time in your test too.',
            },
            { kind: 'code', label: 'Example request', code: TEST_SIGNATURE },
          ],
        },
        {
          id: 'delivery',
          heading: 'Delivery',
          blocks: [
            {
              kind: 'list',
              items: [
                'Any 2xx status counts as delivered. Everything else is a failure, including a redirect.',
                'AlvorPay repeats after 10 seconds, 1, 5 and 15 minutes, then 1, 2, 4, 8 and 12 hours. Each wait can be up to 20% longer.',
                'After ten failures it stops. The event can be sent again from the [webhooks](/webhooks) page.',
                'The same event can arrive more than once, and events can arrive in any order.',
              ],
            },
            {
              kind: 'note',
              tone: 'info',
              text: 'AlvorPay keeps the first 500 bytes of an unsuccessful answer. Do not put personal data in error pages.',
            },
            {
              kind: 'text',
              text: 'If you miss an event, read the payment. The API always has the current status.',
            },
          ],
        },
        {
          id: 'replace',
          heading: 'Replacing a secret',
          blocks: [
            {
              kind: 'steps',
              items: [
                'Create a second secret. From then on, both sign every request.',
                'Start using the new one in your application.',
                'Revoke the old one.',
              ],
            },
          ],
        },
      ],
    },
  },
};
