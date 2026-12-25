import { DocumentationPage } from '../article';
import { ERROR_ANSWER } from './snippets/answers';
import { LIST_PAYMENTS } from './snippets/read';

export const PAYMENTS: DocumentationPage = {
  path: '/docs/payments',
  article: {
    pt: {
      title: 'Pagamentos',
      lead: 'O que cada estado significa, como repetir pedidos em segurança e como tratar os erros.',
      sections: [
        {
          id: 'statuses',
          heading: 'Estados',
          blocks: [
            {
              kind: 'table',
              caption: 'Estados de um pagamento',
              headings: ['Estado', 'Significado', 'Final'],
              rows: [
                ['`CREATED`', 'Registado. Ainda nada foi enviado ao operador', 'Não'],
                ['`PENDING`', 'À espera de ser enviado, ou à espera do cliente', 'Não'],
                [
                  '`PROCESSING`',
                  'O operador está a tratar do pagamento, ou o resultado é desconhecido',
                  'Não',
                ],
                ['`SUCCEEDED`', 'Está confirmado que o cliente pagou', 'Sim'],
                ['`FAILED`', 'Está confirmado que o cliente não foi cobrado', 'Sim'],
                ['`EXPIRED`', 'O tempo terminou e o cliente não foi cobrado', 'Sim'],
                ['`CANCELLED`', 'Cancelado antes de o cliente ser cobrado', 'Sim'],
              ],
            },
            {
              kind: 'note',
              tone: 'warning',
              text: '`PROCESSING` pode durar horas se o operador não der uma resposta clara. Não o trate como uma falha nem crie outro pagamento, porque o cliente pode já ter pago.',
            },
            {
              kind: 'text',
              text: '`SUCCEEDED` significa que o cliente pagou. Não significa que a sua empresa já recebeu o dinheiro.',
            },
          ],
        },
        {
          id: 'failures',
          heading: 'Motivos de falha',
          blocks: [
            {
              kind: 'text',
              text: 'Um pagamento falhado não é um erro da API. O pedido corre bem, e o campo `failureReason` diz o motivo.',
            },
            {
              kind: 'table',
              caption: 'Motivos de falha',
              headings: ['Motivo', 'Significado'],
              rows: [
                ['`INSUFFICIENT_FUNDS`', 'O cliente não tem saldo suficiente'],
                ['`DECLINED`', 'O pagamento foi recusado'],
                ['`INVALID_CUSTOMER`', 'O número não pode fazer este pagamento'],
                ['`PROVIDER_REJECTED`', 'O operador não aceitou o pedido'],
              ],
            },
            {
              kind: 'text',
              text: 'Podem surgir novos motivos. Trate um que não conheça como uma falha comum.',
            },
          ],
        },
        {
          id: 'idempotency',
          heading: 'Repetir em segurança',
          blocks: [
            {
              kind: 'text',
              text: 'Uma ligação pode cair antes de receber a resposta. Repita então o mesmo pedido com a mesma `Idempotency-Key`: o AlvorPay não cria outro pagamento. Use uma chave nova para cada novo pagamento.',
            },
            {
              kind: 'table',
              caption: 'Respostas a uma chave repetida',
              headings: ['Situação', 'Resposta'],
              rows: [
                [
                  'Mesma chave e mesmo pedido',
                  'A resposta original, com o cabeçalho `Idempotency-Replayed: true`. Leia o pagamento para saber o estado atual',
                ],
                [
                  'O primeiro pedido ainda está em curso',
                  '409 `IDEMPOTENCY_KEY_IN_PROGRESS`. Tente daqui a pouco',
                ],
                ['Mesma chave, pedido diferente', '422 `IDEMPOTENCY_KEY_REUSED`'],
                ['O primeiro pedido foi recusado', 'A chave continua livre'],
              ],
            },
            {
              kind: 'text',
              text: 'Uma chave tem de 1 a 100 caracteres visíveis, pertence a uma aplicação e é lembrada durante sete dias.',
            },
          ],
        },
        {
          id: 'references',
          heading: 'A sua referência',
          blocks: [
            {
              kind: 'text',
              text: 'Vários pagamentos podem ter a mesma `merchantReference`, por exemplo quando o primeiro falha. Antes de cobrar de novo a mesma encomenda, procure um pagamento que já tenha corrido bem.',
            },
            { kind: 'examples', examples: LIST_PAYMENTS },
          ],
        },
        {
          id: 'errors',
          heading: 'Erros',
          blocks: [
            {
              kind: 'text',
              text: 'Todos os erros têm o mesmo formato. Decida com base em `code`, porque o texto pode mudar. Indique o `traceId` quando pedir ajuda.',
            },
            { kind: 'code', label: 'Resposta 400', code: ERROR_ANSWER },
            {
              kind: 'text',
              text: 'Uma resposta 429 significa demasiados pedidos. O cabeçalho `Retry-After` diz quantos segundos esperar. A lista completa está na [referência da API](/api-reference).',
            },
          ],
        },
      ],
    },
    en: {
      title: 'Payments',
      lead: 'What each status means, how to repeat requests safely and how to handle errors.',
      sections: [
        {
          id: 'statuses',
          heading: 'Statuses',
          blocks: [
            {
              kind: 'table',
              caption: 'Statuses of a payment',
              headings: ['Status', 'Meaning', 'Final'],
              rows: [
                ['`CREATED`', 'Recorded. Nothing has been sent to the provider yet', 'No'],
                ['`PENDING`', 'Waiting to be sent, or waiting for the customer', 'No'],
                [
                  '`PROCESSING`',
                  'The provider is working on the payment, or the result is unknown',
                  'No',
                ],
                ['`SUCCEEDED`', 'It is confirmed that the customer paid', 'Yes'],
                ['`FAILED`', 'It is confirmed that the customer was not charged', 'Yes'],
                ['`EXPIRED`', 'Time ran out and the customer was not charged', 'Yes'],
                ['`CANCELLED`', 'Cancelled before the customer was charged', 'Yes'],
              ],
            },
            {
              kind: 'note',
              tone: 'warning',
              text: '`PROCESSING` can last for hours if the provider gives no clear answer. Do not treat it as a failure or create another payment, because the customer may already have paid.',
            },
            {
              kind: 'text',
              text: '`SUCCEEDED` means that the customer paid. It does not mean that your business has received the money.',
            },
          ],
        },
        {
          id: 'failures',
          heading: 'Failure reasons',
          blocks: [
            {
              kind: 'text',
              text: 'A failed payment is not an API error. The request succeeds, and the field `failureReason` gives the reason.',
            },
            {
              kind: 'table',
              caption: 'Failure reasons',
              headings: ['Reason', 'Meaning'],
              rows: [
                ['`INSUFFICIENT_FUNDS`', 'The customer has too little money'],
                ['`DECLINED`', 'The payment was declined'],
                ['`INVALID_CUSTOMER`', 'The number cannot make this payment'],
                ['`PROVIDER_REJECTED`', 'The provider did not accept the request'],
              ],
            },
            {
              kind: 'text',
              text: 'New reasons can appear. Treat one that you do not know as an ordinary failure.',
            },
          ],
        },
        {
          id: 'idempotency',
          heading: 'Repeating safely',
          blocks: [
            {
              kind: 'text',
              text: 'A connection can drop before the answer arrives. Then repeat the same request with the same `Idempotency-Key`: AlvorPay creates no second payment. Use a new key for each new payment.',
            },
            {
              kind: 'table',
              caption: 'Answers to a repeated key',
              headings: ['Situation', 'Answer'],
              rows: [
                [
                  'Same key and same request',
                  'The original answer, with the header `Idempotency-Replayed: true`. Read the payment for its current status',
                ],
                [
                  'The first request is still running',
                  '409 `IDEMPOTENCY_KEY_IN_PROGRESS`. Try again shortly',
                ],
                ['Same key, different request', '422 `IDEMPOTENCY_KEY_REUSED`'],
                ['The first request was refused', 'The key is still free'],
              ],
            },
            {
              kind: 'text',
              text: 'A key has 1 to 100 visible characters, belongs to one application and is remembered for seven days.',
            },
          ],
        },
        {
          id: 'references',
          heading: 'Your own reference',
          blocks: [
            {
              kind: 'text',
              text: 'Several payments can have the same `merchantReference`, for example when the first one fails. Before charging for the same order again, look for a payment that already succeeded.',
            },
            { kind: 'examples', examples: LIST_PAYMENTS },
          ],
        },
        {
          id: 'errors',
          heading: 'Errors',
          blocks: [
            {
              kind: 'text',
              text: 'All errors have the same format. Decide by `code`, because the text can change. Quote the `traceId` when you ask for help.',
            },
            { kind: 'code', label: 'Answer 400', code: ERROR_ANSWER },
            {
              kind: 'text',
              text: 'A 429 answer means too many requests. The `Retry-After` header says how many seconds to wait. The full list is in the [API reference](/api-reference).',
            },
          ],
        },
      ],
    },
  },
};
