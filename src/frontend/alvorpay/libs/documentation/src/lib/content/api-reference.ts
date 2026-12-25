import { DocumentationPage } from '../article';
import { APPLICATION_ANSWER, ERROR_ANSWER, PAGE_ANSWER, PAYMENT_ANSWER } from './snippets/answers';
import { CREATE_PAYMENT } from './snippets/create-payment';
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
