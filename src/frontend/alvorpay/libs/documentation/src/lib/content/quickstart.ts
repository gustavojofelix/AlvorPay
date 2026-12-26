import { DocumentationPage } from '../article';
import { APPLICATION_ANSWER, PAYMENT_ANSWER } from './snippets/answers';
import { CREATE_PAYMENT } from './snippets/create-payment';
import { CURRENT_APPLICATION, READ_PAYMENT } from './snippets/read';

export const QUICKSTART: DocumentationPage = {
  path: '/docs/quickstart',
  article: {
    pt: {
      title: 'Primeiros passos',
      lead: 'Confirme a sua chave, crie um pagamento de teste e leia o resultado.',
      sections: [
        {
          id: 'before',
          heading: 'Antes de começar',
          blocks: [
            {
              kind: 'text',
              text: 'Precisa de uma chave de API do ambiente de testes, que se cria na página de [chaves de API](/api-keys), e do endereço da API, que a equipa da Alvor indica.',
            },
            {
              kind: 'text',
              text: 'Os exemplos leem os dois valores de variáveis de ambiente, `ALVORPAY_URL` e `ALVORPAY_KEY`. Assim, a chave nunca fica no código.',
            },
          ],
        },
        {
          id: 'check-key',
          heading: '1. Confirmar a chave',
          blocks: [
            {
              kind: 'text',
              text: 'Este pedido mostra a que aplicação e empresa a chave pertence, e que métodos de pagamento estão ativos.',
            },
            { kind: 'examples', examples: CURRENT_APPLICATION },
            { kind: 'code', label: 'Resposta 200', code: APPLICATION_ANSWER },
          ],
        },
        {
          id: 'create',
          heading: '2. Criar um pagamento',
          blocks: [
            {
              kind: 'text',
              text: 'O valor é um número inteiro de centavos: `15000` são 150,00 MZN. O cabeçalho `Idempotency-Key` permite repetir o pedido sem cobrar duas vezes.',
            },
            { kind: 'examples', examples: CREATE_PAYMENT },
            { kind: 'code', label: 'Resposta 201', code: PAYMENT_ANSWER },
          ],
        },
        {
          id: 'result',
          heading: '3. Saber o resultado',
          blocks: [
            {
              kind: 'text',
              text: 'Leia o pagamento com o `id` da resposta até o estado ser `SUCCEEDED`, `FAILED`, `EXPIRED` ou `CANCELLED`.',
            },
            { kind: 'examples', examples: READ_PAYMENT },
            {
              kind: 'text',
              text: 'Numa aplicação real, use [webhooks](/docs/webhooks) em vez de perguntar repetidamente.',
            },
          ],
        },
        {
          id: 'next',
          heading: 'A seguir',
          blocks: [
            {
              kind: 'list',
              items: [
                'Experimente falhas e demoras no [ambiente de testes](/sandbox).',
                'Leia o que cada [estado de pagamento](/docs/payments) significa.',
              ],
            },
          ],
        },
      ],
    },
    en: {
      title: 'Quickstart',
      lead: 'Check your key, create a test payment and read the result.',
      sections: [
        {
          id: 'before',
          heading: 'Before you start',
          blocks: [
            {
              kind: 'text',
              text: 'You need an API key for the sandbox, which you create on the [API keys](/api-keys) page, and the address of the API, which Alvor staff tell you.',
            },
            {
              kind: 'text',
              text: 'The examples read both values from environment variables, `ALVORPAY_URL` and `ALVORPAY_KEY`. This keeps the key out of your code.',
            },
          ],
        },
        {
          id: 'check-key',
          heading: '1. Check the key',
          blocks: [
            {
              kind: 'text',
              text: 'This request shows which application and business the key belongs to, and which payment methods are enabled.',
            },
            { kind: 'examples', examples: CURRENT_APPLICATION },
            { kind: 'code', label: 'Answer 200', code: APPLICATION_ANSWER },
          ],
        },
        {
          id: 'create',
          heading: '2. Create a payment',
          blocks: [
            {
              kind: 'text',
              text: 'The amount is a whole number of centavos: `15000` is 150.00 MZN. The `Idempotency-Key` header lets you repeat the request without charging twice.',
            },
            { kind: 'examples', examples: CREATE_PAYMENT },
            { kind: 'code', label: 'Answer 201', code: PAYMENT_ANSWER },
          ],
        },
        {
          id: 'result',
          heading: '3. Learn the result',
          blocks: [
            {
              kind: 'text',
              text: 'Read the payment with the `id` of the answer until its status is `SUCCEEDED`, `FAILED`, `EXPIRED` or `CANCELLED`.',
            },
            { kind: 'examples', examples: READ_PAYMENT },
            {
              kind: 'text',
              text: 'In a real application, use [webhooks](/docs/webhooks) instead of asking again and again.',
            },
          ],
        },
        {
          id: 'next',
          heading: 'What next',
          blocks: [
            {
              kind: 'list',
              items: [
                'Try failures and delays in the [sandbox](/sandbox).',
                'Read what each [payment status](/docs/payments) means.',
              ],
            },
          ],
        },
      ],
    },
  },
};
