import { DocumentationPage } from '../article';

export const OVERVIEW: DocumentationPage = {
  path: '/docs',
  article: {
    pt: {
      title: 'Documentação',
      lead: 'O AlvorPay dá à sua aplicação uma única API para pedir pagamentos em meticais e saber como terminaram.',
      sections: [
        {
          id: 'start',
          heading: 'Por onde começar',
          blocks: [
            {
              kind: 'links',
              links: [
                {
                  icon: 'quickstart',
                  title: 'Primeiros passos',
                  description: 'Do primeiro pedido a um pagamento terminado.',
                  link: '/docs/quickstart',
                },
                {
                  icon: 'authentication',
                  title: 'Autenticação',
                  description: 'Usar, guardar e substituir chaves de API.',
                  link: '/docs/authentication',
                },
                {
                  icon: 'payments',
                  title: 'Pagamentos',
                  description: 'Estados, repetições seguras e erros.',
                  link: '/docs/payments',
                },
                {
                  icon: 'webhooks',
                  title: 'Webhooks',
                  description: 'Receber e confirmar avisos do AlvorPay.',
                  link: '/docs/webhooks',
                },
                {
                  icon: 'apiReference',
                  title: 'Referência da API',
                  description: 'Todos os pedidos, campos e códigos.',
                  link: '/api-reference',
                },
                {
                  icon: 'sandbox',
                  title: 'Ambiente de testes',
                  description: 'Criar pagamentos sem envolver dinheiro.',
                  link: '/sandbox',
                },
              ],
            },
          ],
        },
        {
          id: 'how',
          heading: 'Como funciona um pagamento',
          blocks: [
            {
              kind: 'steps',
              items: [
                'A sua aplicação cria um pagamento. O AlvorPay regista-o e responde logo com o estado `PENDING`.',
                'O AlvorPay envia o pedido ao operador, e o cliente autoriza-o.',
                'Quando há um resultado confirmado, o pagamento recebe o seu estado final e o AlvorPay avisa o seu servidor com um [webhook](/docs/webhooks).',
              ],
            },
            {
              kind: 'note',
              tone: 'warning',
              text: 'A resposta ao criar um pagamento nunca significa que o cliente pagou. Entregue o produto só quando o estado for `SUCCEEDED`.',
            },
          ],
        },
        {
          id: 'availability',
          heading: 'O que está disponível',
          blocks: [
            {
              kind: 'text',
              text: 'A API está em desenvolvimento. Reconhece os métodos `MPESA`, `EMOLA`, `VISA` e `MASTERCARD`, mas isso não significa que já os possa usar: cada um depende de um acordo com o operador e tem de estar ativo para a sua empresa.',
            },
            {
              kind: 'text',
              text: 'No [ambiente de testes](/sandbox), todos os pagamentos e reembolsos são simulados. Nenhum operador real está ligado neste momento.',
            },
          ],
        },
      ],
    },
    en: {
      title: 'Documentation',
      lead: 'AlvorPay gives your application one API to request payments in meticais and learn how they ended.',
      sections: [
        {
          id: 'start',
          heading: 'Where to start',
          blocks: [
            {
              kind: 'links',
              links: [
                {
                  icon: 'quickstart',
                  title: 'Quickstart',
                  description: 'From the first request to a finished payment.',
                  link: '/docs/quickstart',
                },
                {
                  icon: 'authentication',
                  title: 'Authentication',
                  description: 'Using, storing and replacing API keys.',
                  link: '/docs/authentication',
                },
                {
                  icon: 'payments',
                  title: 'Payments',
                  description: 'Statuses, safe retries and errors.',
                  link: '/docs/payments',
                },
                {
                  icon: 'webhooks',
                  title: 'Webhooks',
                  description: 'Receiving and checking messages from AlvorPay.',
                  link: '/docs/webhooks',
                },
                {
                  icon: 'apiReference',
                  title: 'API reference',
                  description: 'Every request, field and code.',
                  link: '/api-reference',
                },
                {
                  icon: 'sandbox',
                  title: 'Sandbox',
                  description: 'Creating payments without any money.',
                  link: '/sandbox',
                },
              ],
            },
          ],
        },
        {
          id: 'how',
          heading: 'How a payment works',
          blocks: [
            {
              kind: 'steps',
              items: [
                'Your application creates a payment. AlvorPay records it and answers at once with the status `PENDING`.',
                'AlvorPay sends the request to the provider, and the customer authorises it.',
                'Once there is a confirmed result, the payment gets its final status and AlvorPay tells your server with a [webhook](/docs/webhooks).',
              ],
            },
            {
              kind: 'note',
              tone: 'warning',
              text: 'The answer to creating a payment never means that the customer has paid. Deliver the product only when the status is `SUCCEEDED`.',
            },
          ],
        },
        {
          id: 'availability',
          heading: 'What is available',
          blocks: [
            {
              kind: 'text',
              text: 'The API is in development. It recognises the methods `MPESA`, `EMOLA`, `VISA` and `MASTERCARD`, but that does not mean that you can use them yet: each one depends on an agreement with the provider and must be enabled for your business.',
            },
            {
              kind: 'text',
              text: 'In the [sandbox](/sandbox), every payment and refund is simulated. No real provider is connected at the moment.',
            },
          ],
        },
      ],
    },
  },
};
