import { DocumentationPage } from '../article';
import {
  APPLICATION_ANSWER,
  CHECKOUT_ANSWER,
  ERROR_ANSWER,
  PAGE_ANSWER,
  PAYMENT_ANSWER,
  REFUND_ANSWER,
} from './snippets/answers';
import { CREATE_PAYMENT } from './snippets/create-payment';
import { CREATE_CHECKOUT, CREATE_REFUND } from './snippets/post';
import { CURRENT_APPLICATION, LIST_PAYMENTS, READ_PAYMENT } from './snippets/read';

export const API_REFERENCE: DocumentationPage = {
  path: '/api-reference',
  article: {
    pt: {
      title: 'Referência da API',
      lead: 'Os pedidos que existem hoje. Todos usam JSON, começam por `/api/v1` e precisam de uma [chave de API](/docs/authentication).',
      sections: [
        {
          id: 'conventions',
          heading: 'Convenções',
          blocks: [
            {
              kind: 'list',
              items: [
                'Os valores são números inteiros de centavos, com a moeda à parte.',
                'As datas estão em UTC, no formato ISO 8601.',
                'Os identificadores são UUID.',
                'Ignore os campos que não conheça. Novos campos não mudam a versão da API.',
              ],
            },
          ],
        },
        {
          id: 'current-application',
          heading: 'Ler a aplicação atual',
          blocks: [
            { kind: 'endpoint', method: 'GET', path: '/api/v1/applications/current' },
            {
              kind: 'text',
              text: 'Mostra a aplicação e a empresa da chave, e os métodos de pagamento ativos.',
            },
            { kind: 'examples', examples: CURRENT_APPLICATION },
            { kind: 'code', label: 'Resposta 200', code: APPLICATION_ANSWER },
          ],
        },
        {
          id: 'create-payment',
          heading: 'Criar um pagamento',
          blocks: [
            { kind: 'endpoint', method: 'POST', path: '/api/v1/payments' },
            {
              kind: 'text',
              text: 'Regista o pagamento e responde logo com o estado `PENDING`. O cliente recebe o pedido depois.',
            },
            {
              kind: 'table',
              caption: 'Campos do pedido',
              headings: ['Campo', 'Tipo', 'Descrição'],
              rows: [
                ['`Idempotency-Key`', 'cabeçalho', 'Obrigatório. De 1 a 100 caracteres visíveis'],
                [
                  '`merchantReference`',
                  'texto',
                  'Obrigatório. De 1 a 100 letras, algarismos, pontos, hífenes, barras ou sublinhados',
                ],
                ['`amount`', 'inteiro', 'Obrigatório. Em centavos, maior do que zero'],
                ['`currency`', 'texto', 'Obrigatório. Só `MZN`'],
                ['`method`', 'texto', 'Obrigatório. `MPESA`, `EMOLA`, `VISA` ou `MASTERCARD`'],
                [
                  '`customerPhoneNumber`',
                  'texto',
                  'Obrigatório. Número móvel moçambicano com o indicativo e sem +, como `258841234567`',
                ],
              ],
            },
            { kind: 'examples', examples: CREATE_PAYMENT },
            { kind: 'code', label: 'Resposta 201', code: PAYMENT_ANSWER },
          ],
        },
        {
          id: 'read-payment',
          heading: 'Ler um pagamento',
          blocks: [
            { kind: 'endpoint', method: 'GET', path: '/api/v1/payments/{id}' },
            {
              kind: 'table',
              caption: 'Campos de um pagamento',
              headings: ['Campo', 'Tipo', 'Descrição'],
              rows: [
                ['`id`', 'UUID', 'ID do pagamento'],
                ['`merchantReference`', 'texto', 'A sua referência'],
                ['`amount`, `currency`', 'inteiro, texto', 'Valor em centavos, e a moeda'],
                ['`method`', 'texto', 'Método de pagamento'],
                ['`status`', 'texto', 'Um dos [estados](/docs/payments)'],
                ['`failureReason`', 'texto ou null', 'Motivo, quando o estado é `FAILED`'],
                ['`providerReference`', 'texto ou null', 'Referência do operador, quando existe'],
                ['`customerPhoneNumber`', 'texto', 'Só se veem os últimos três dígitos'],
                ['`createdAt`, `updatedAt`', 'data', 'Criação e última alteração'],
                ['`expiresAt`', 'data ou null', 'Quando termina o tempo para pagar'],
                ['`refundedAmount`', 'inteiro', 'Quanto já foi devolvido, em centavos'],
                [
                  '`settlementStatus`',
                  'texto',
                  '`NOT_DUE`, depois `AWAITING`. Separado do estado do pagamento',
                ],
                ['`cancelRequestedAt`', 'data ou null', 'Quando foi pedido o cancelamento'],
              ],
            },
            { kind: 'examples', examples: READ_PAYMENT },
            { kind: 'code', label: 'Resposta 200', code: PAYMENT_ANSWER },
          ],
        },
        {
          id: 'list-payments',
          heading: 'Listar pagamentos',
          blocks: [
            { kind: 'endpoint', method: 'GET', path: '/api/v1/payments' },
            {
              kind: 'text',
              text: 'Devolve os pagamentos da aplicação, do mais recente para o mais antigo.',
            },
            {
              kind: 'table',
              caption: 'Parâmetros',
              headings: ['Parâmetro', 'Tipo', 'Descrição'],
              rows: [
                [
                  '`merchantReference`',
                  'texto',
                  'Opcional. Só os pagamentos com esta referência completa',
                ],
                ['`status`, `method`', 'texto', 'Opcionais. Só este estado ou método'],
                [
                  '`from`, `to`',
                  'data',
                  'Opcionais. Primeiro e último dia, em Maputo, como `2026-01-31`',
                ],
                ['`limit`', 'inteiro', 'Opcional. De 1 a 100, normalmente 20'],
                ['`cursor`', 'UUID', 'Opcional. O `nextCursor` da resposta anterior'],
              ],
            },
            { kind: 'examples', examples: LIST_PAYMENTS },
            { kind: 'code', label: 'Resposta 200', code: PAGE_ANSWER },
            { kind: 'text', text: 'Quando `nextCursor` é null, chegou à última página.' },
          ],
        },
        {
          id: 'payment-events',
          heading: 'Ler o histórico de um pagamento',
          blocks: [
            { kind: 'endpoint', method: 'GET', path: '/api/v1/payments/{id}/events' },
            {
              kind: 'text',
              text: 'Devolve cada mudança de estado, com o motivo, a origem e a data, da mais antiga para a mais recente.',
            },
          ],
        },
        {
          id: 'cancel-payment',
          heading: 'Cancelar um pagamento',
          blocks: [
            { kind: 'endpoint', method: 'POST', path: '/api/v1/payments/{id}/cancellation' },
            {
              kind: 'text',
              text: 'Um pagamento que ainda não foi enviado ao operador é cancelado logo. Nos outros casos, o AlvorPay pede o cancelamento ao operador e `cancelRequestedAt` mostra o pedido.',
            },
            {
              kind: 'note',
              tone: 'warning',
              text: 'O pagamento ainda pode ter sucesso depois do pedido, porque o cliente pode ser mais rápido. Espere pelo estado final.',
            },
          ],
        },
        {
          id: 'create-refund',
          heading: 'Reembolsar',
          blocks: [
            { kind: 'endpoint', method: 'POST', path: '/api/v1/payments/{id}/refunds' },
            {
              kind: 'table',
              caption: 'Campos do pedido',
              headings: ['Campo', 'Tipo', 'Descrição'],
              rows: [
                ['`Idempotency-Key`', 'cabeçalho', 'Obrigatório. De 1 a 100 caracteres visíveis'],
                ['`amount`', 'inteiro', 'Opcional. Em centavos. Sem ele, devolve tudo o que resta'],
                ['`reason`', 'texto', 'Obrigatório. Até 500 caracteres'],
              ],
            },
            { kind: 'examples', examples: CREATE_REFUND },
            { kind: 'code', label: 'Resposta 201', code: REFUND_ANSWER },
            {
              kind: 'list',
              items: [
                'Só um pagamento `SUCCEEDED` pode ser reembolsado, e mantém esse estado.',
                'Um reembolso é `PENDING`, `PROCESSING`, `SUCCEEDED` ou `FAILED`.',
                'Os reembolsos nunca somam mais do que o pagamento.',
                'O operador decide se aceita reembolsos totais ou parciais.',
              ],
            },
          ],
        },
        {
          id: 'read-refunds',
          heading: 'Ler reembolsos',
          blocks: [
            { kind: 'endpoint', method: 'GET', path: '/api/v1/payments/{id}/refunds' },
            { kind: 'endpoint', method: 'GET', path: '/api/v1/refunds/{id}' },
            {
              kind: 'text',
              text: 'O primeiro pedido devolve todos os reembolsos de um pagamento. O segundo devolve um só.',
            },
          ],
        },
        {
          id: 'create-checkout',
          heading: 'Criar uma página de pagamento',
          blocks: [
            { kind: 'endpoint', method: 'POST', path: '/api/v1/checkout-sessions' },
            {
              kind: 'text',
              text: 'O cliente escolhe o método e escreve o número numa página do AlvorPay. O seu servidor decide tudo o resto. Envie o cliente para o `url` da resposta.',
            },
            {
              kind: 'table',
              caption: 'Campos do pedido',
              headings: ['Campo', 'Tipo', 'Descrição'],
              rows: [
                ['`Idempotency-Key`', 'cabeçalho', 'Obrigatório. De 1 a 100 caracteres visíveis'],
                [
                  '`merchantReference`, `amount`, `currency`',
                  'texto, inteiro, texto',
                  'Obrigatórios, como num pagamento',
                ],
                ['`description`', 'texto', 'Opcional. O cliente vê-a'],
                ['`methods`', 'lista', 'Opcional. Limita os métodos oferecidos'],
                [
                  '`returnUrl`, `cancelUrl`',
                  'texto',
                  'Opcionais. Endereços https para onde o cliente volta',
                ],
                ['`expiresInMinutes`', 'inteiro', 'Opcional. De 1 a 1440, normalmente 60'],
              ],
            },
            { kind: 'examples', examples: CREATE_CHECKOUT },
            { kind: 'code', label: 'Resposta 201', code: CHECKOUT_ANSWER },
            {
              kind: 'note',
              tone: 'warning',
              text: 'O regresso do cliente ao `returnUrl` não prova que pagou. Espere pelo [webhook](/docs/webhooks) ou leia a sessão.',
            },
          ],
        },
        {
          id: 'read-checkout',
          heading: 'Ler uma página de pagamento',
          blocks: [
            { kind: 'endpoint', method: 'GET', path: '/api/v1/checkout-sessions/{id}' },
            {
              kind: 'text',
              text: 'O `paymentId` mostra o último pagamento da sessão, quando existe.',
            },
          ],
        },
        {
          id: 'errors',
          heading: 'Erros',
          blocks: [
            {
              kind: 'text',
              text: 'Os erros seguem a norma RFC 9457, com um `code` estável e um `traceId`.',
            },
            { kind: 'code', label: 'Resposta 400', code: ERROR_ANSWER },
            {
              kind: 'table',
              caption: 'Erros',
              headings: ['Estado', 'Código', 'Significado'],
              rows: [
                ['400', '`VALIDATION_FAILED`', 'Dados inválidos. O campo `errors` diz quais'],
                ['401', '', 'Chave em falta ou inválida'],
                [
                  '403',
                  '`MERCHANT_SUSPENDED`',
                  'A empresa está suspensa e não pode criar pagamentos',
                ],
                [
                  '404',
                  '`PAYMENT_NOT_FOUND`',
                  'O pagamento não existe ou pertence a outra aplicação',
                ],
                [
                  '409',
                  '`IDEMPOTENCY_KEY_IN_PROGRESS`',
                  'O primeiro pedido com esta chave ainda está em curso',
                ],
                ['422', '`IDEMPOTENCY_KEY_REUSED`', 'A chave já foi usada com um pedido diferente'],
                [
                  '422',
                  '`PAYMENT_METHOD_NOT_AVAILABLE`',
                  'O AlvorPay não oferece este método neste momento',
                ],
                [
                  '422',
                  '`PAYMENT_METHOD_NOT_ENABLED`',
                  'O método não está ativo para a sua empresa',
                ],
                [
                  '422',
                  '`PAYMENT_NOT_CANCELLABLE`, `CANCELLATION_NOT_SUPPORTED`',
                  'O pagamento terminou, ou o operador não o pode cancelar',
                ],
                [
                  '422',
                  '`PAYMENT_NOT_REFUNDABLE`, `REFUND_TOO_LARGE`',
                  'O pagamento não teve sucesso, ou resta menos do que pediu',
                ],
                [
                  '422',
                  '`REFUND_NOT_SUPPORTED`, `PARTIAL_REFUND_NOT_SUPPORTED`',
                  'O operador não faz este reembolso',
                ],
                ['429', '', 'Demasiados pedidos. Espere os segundos indicados em `Retry-After`'],
                ['500, 503', '', 'Falha no AlvorPay'],
              ],
            },
          ],
        },
      ],
    },
    en: {
      title: 'API reference',
      lead: 'The requests that exist today. All of them use JSON, start with `/api/v1` and need an [API key](/docs/authentication).',
      sections: [
        {
          id: 'conventions',
          heading: 'Conventions',
          blocks: [
            {
              kind: 'list',
              items: [
                'Amounts are whole numbers of centavos, with the currency beside them.',
                'Dates are in UTC, in ISO 8601 format.',
                'Identifiers are UUIDs.',
                'Ignore fields that you do not know. New fields do not change the version of the API.',
              ],
            },
          ],
        },
        {
          id: 'current-application',
          heading: 'Read the current application',
          blocks: [
            { kind: 'endpoint', method: 'GET', path: '/api/v1/applications/current' },
            {
              kind: 'text',
              text: 'Shows the application and business of the key, and the enabled payment methods.',
            },
            { kind: 'examples', examples: CURRENT_APPLICATION },
            { kind: 'code', label: 'Answer 200', code: APPLICATION_ANSWER },
          ],
        },
        {
          id: 'create-payment',
          heading: 'Create a payment',
          blocks: [
            { kind: 'endpoint', method: 'POST', path: '/api/v1/payments' },
            {
              kind: 'text',
              text: 'Records the payment and answers at once with the status `PENDING`. The customer is asked to pay afterwards.',
            },
            {
              kind: 'table',
              caption: 'Request fields',
              headings: ['Field', 'Type', 'Description'],
              rows: [
                ['`Idempotency-Key`', 'header', 'Required. 1 to 100 visible characters'],
                [
                  '`merchantReference`',
                  'text',
                  'Required. 1 to 100 letters, digits, dots, dashes, slashes or underscores',
                ],
                ['`amount`', 'integer', 'Required. In centavos, greater than zero'],
                ['`currency`', 'text', 'Required. Only `MZN`'],
                ['`method`', 'text', 'Required. `MPESA`, `EMOLA`, `VISA` or `MASTERCARD`'],
                [
                  '`customerPhoneNumber`',
                  'text',
                  'Required. A Mozambican mobile number with the country code and no +, such as `258841234567`',
                ],
              ],
            },
            { kind: 'examples', examples: CREATE_PAYMENT },
            { kind: 'code', label: 'Answer 201', code: PAYMENT_ANSWER },
          ],
        },
        {
          id: 'read-payment',
          heading: 'Read a payment',
          blocks: [
            { kind: 'endpoint', method: 'GET', path: '/api/v1/payments/{id}' },
            {
              kind: 'table',
              caption: 'Fields of a payment',
              headings: ['Field', 'Type', 'Description'],
              rows: [
                ['`id`', 'UUID', 'Payment ID'],
                ['`merchantReference`', 'text', 'Your own reference'],
                ['`amount`, `currency`', 'integer, text', 'Amount in centavos, and the currency'],
                ['`method`', 'text', 'Payment method'],
                ['`status`', 'text', 'One of the [statuses](/docs/payments)'],
                ['`failureReason`', 'text or null', 'The reason, when the status is `FAILED`'],
                [
                  '`providerReference`',
                  'text or null',
                  'Reference of the provider, when there is one',
                ],
                ['`customerPhoneNumber`', 'text', 'Only the last three digits are visible'],
                ['`createdAt`, `updatedAt`', 'date', 'Creation and last change'],
                ['`expiresAt`', 'date or null', 'When the time to pay runs out'],
                ['`refundedAmount`', 'integer', 'How much was given back, in centavos'],
                [
                  '`settlementStatus`',
                  'text',
                  '`NOT_DUE`, then `AWAITING`. Separate from the payment status',
                ],
                ['`cancelRequestedAt`', 'date or null', 'When cancellation was requested'],
              ],
            },
            { kind: 'examples', examples: READ_PAYMENT },
            { kind: 'code', label: 'Answer 200', code: PAYMENT_ANSWER },
          ],
        },
        {
          id: 'list-payments',
          heading: 'List payments',
          blocks: [
            { kind: 'endpoint', method: 'GET', path: '/api/v1/payments' },
            { kind: 'text', text: 'Returns the payments of the application, newest first.' },
            {
              kind: 'table',
              caption: 'Parameters',
              headings: ['Parameter', 'Type', 'Description'],
              rows: [
                [
                  '`merchantReference`',
                  'text',
                  'Optional. Only payments with this whole reference',
                ],
                ['`status`, `method`', 'text', 'Optional. Only this status or method'],
                [
                  '`from`, `to`',
                  'date',
                  'Optional. First and last day, in Maputo, such as `2026-01-31`',
                ],
                ['`limit`', 'integer', 'Optional. From 1 to 100, normally 20'],
                ['`cursor`', 'UUID', 'Optional. The `nextCursor` of the previous answer'],
              ],
            },
            { kind: 'examples', examples: LIST_PAYMENTS },
            { kind: 'code', label: 'Answer 200', code: PAGE_ANSWER },
            { kind: 'text', text: 'When `nextCursor` is null, you have reached the last page.' },
          ],
        },
        {
          id: 'payment-events',
          heading: 'Read the history of a payment',
          blocks: [
            { kind: 'endpoint', method: 'GET', path: '/api/v1/payments/{id}/events' },
            {
              kind: 'text',
              text: 'Returns each change of status, with its reason, source and date, oldest first.',
            },
          ],
        },
        {
          id: 'cancel-payment',
          heading: 'Cancel a payment',
          blocks: [
            { kind: 'endpoint', method: 'POST', path: '/api/v1/payments/{id}/cancellation' },
            {
              kind: 'text',
              text: 'A payment that was not sent to the provider yet is cancelled at once. Otherwise AlvorPay asks the provider, and `cancelRequestedAt` shows the request.',
            },
            {
              kind: 'note',
              tone: 'warning',
              text: 'The payment can still succeed after the request, because the customer may be faster. Wait for the final status.',
            },
          ],
        },
        {
          id: 'create-refund',
          heading: 'Refund',
          blocks: [
            { kind: 'endpoint', method: 'POST', path: '/api/v1/payments/{id}/refunds' },
            {
              kind: 'table',
              caption: 'Request fields',
              headings: ['Field', 'Type', 'Description'],
              rows: [
                ['`Idempotency-Key`', 'header', 'Required. 1 to 100 visible characters'],
                [
                  '`amount`',
                  'integer',
                  'Optional. In centavos. Without it, everything that is left is refunded',
                ],
                ['`reason`', 'text', 'Required. Up to 500 characters'],
              ],
            },
            { kind: 'examples', examples: CREATE_REFUND },
            { kind: 'code', label: 'Answer 201', code: REFUND_ANSWER },
            {
              kind: 'list',
              items: [
                'Only a `SUCCEEDED` payment can be refunded, and it keeps that status.',
                'A refund is `PENDING`, `PROCESSING`, `SUCCEEDED` or `FAILED`.',
                'Refunds never total more than the payment.',
                'The provider decides whether it accepts full or partial refunds.',
              ],
            },
          ],
        },
        {
          id: 'read-refunds',
          heading: 'Read refunds',
          blocks: [
            { kind: 'endpoint', method: 'GET', path: '/api/v1/payments/{id}/refunds' },
            { kind: 'endpoint', method: 'GET', path: '/api/v1/refunds/{id}' },
            {
              kind: 'text',
              text: 'The first request returns every refund of a payment. The second returns a single one.',
            },
          ],
        },
        {
          id: 'create-checkout',
          heading: 'Create a payment page',
          blocks: [
            { kind: 'endpoint', method: 'POST', path: '/api/v1/checkout-sessions' },
            {
              kind: 'text',
              text: 'The customer chooses the method and enters the number on a page of AlvorPay. Your server decides everything else. Send the customer to the `url` of the answer.',
            },
            {
              kind: 'table',
              caption: 'Request fields',
              headings: ['Field', 'Type', 'Description'],
              rows: [
                ['`Idempotency-Key`', 'header', 'Required. 1 to 100 visible characters'],
                [
                  '`merchantReference`, `amount`, `currency`',
                  'text, integer, text',
                  'Required, as for a payment',
                ],
                ['`description`', 'text', 'Optional. The customer sees it'],
                ['`methods`', 'list', 'Optional. Limits the methods on offer'],
                [
                  '`returnUrl`, `cancelUrl`',
                  'text',
                  'Optional. The https addresses that the customer returns to',
                ],
                ['`expiresInMinutes`', 'integer', 'Optional. From 1 to 1440, normally 60'],
              ],
            },
            { kind: 'examples', examples: CREATE_CHECKOUT },
            { kind: 'code', label: 'Answer 201', code: CHECKOUT_ANSWER },
            {
              kind: 'note',
              tone: 'warning',
              text: 'The customer’s return to `returnUrl` does not prove that they paid. Wait for the [webhook](/docs/webhooks) or read the session.',
            },
          ],
        },
        {
          id: 'read-checkout',
          heading: 'Read a payment page',
          blocks: [
            { kind: 'endpoint', method: 'GET', path: '/api/v1/checkout-sessions/{id}' },
            {
              kind: 'text',
              text: '`paymentId` shows the latest payment of the session, when there is one.',
            },
          ],
        },
        {
          id: 'errors',
          heading: 'Errors',
          blocks: [
            {
              kind: 'text',
              text: 'Errors follow the RFC 9457 standard, with a stable `code` and a `traceId`.',
            },
            { kind: 'code', label: 'Answer 400', code: ERROR_ANSWER },
            {
              kind: 'table',
              caption: 'Errors',
              headings: ['Status', 'Code', 'Meaning'],
              rows: [
                ['400', '`VALIDATION_FAILED`', 'Invalid data. The field `errors` says which'],
                ['401', '', 'Missing or invalid key'],
                [
                  '403',
                  '`MERCHANT_SUSPENDED`',
                  'The business is suspended and cannot create payments',
                ],
                [
                  '404',
                  '`PAYMENT_NOT_FOUND`',
                  'The payment does not exist or belongs to another application',
                ],
                [
                  '409',
                  '`IDEMPOTENCY_KEY_IN_PROGRESS`',
                  'The first request with this key is still running',
                ],
                [
                  '422',
                  '`IDEMPOTENCY_KEY_REUSED`',
                  'The key was already used with a different request',
                ],
                [
                  '422',
                  '`PAYMENT_METHOD_NOT_AVAILABLE`',
                  'AlvorPay does not offer this method at the moment',
                ],
                [
                  '422',
                  '`PAYMENT_METHOD_NOT_ENABLED`',
                  'The method is not enabled for your business',
                ],
                [
                  '422',
                  '`PAYMENT_NOT_CANCELLABLE`, `CANCELLATION_NOT_SUPPORTED`',
                  'The payment has finished, or the provider cannot cancel it',
                ],
                [
                  '422',
                  '`PAYMENT_NOT_REFUNDABLE`, `REFUND_TOO_LARGE`',
                  'The payment did not succeed, or less is left than you asked for',
                ],
                [
                  '422',
                  '`REFUND_NOT_SUPPORTED`, `PARTIAL_REFUND_NOT_SUPPORTED`',
                  'The provider cannot make this refund',
                ],
                ['429', '', 'Too many requests. Wait for the seconds in `Retry-After`'],
                ['500, 503', '', 'Fault inside AlvorPay'],
              ],
            },
          ],
        },
      ],
    },
  },
};
