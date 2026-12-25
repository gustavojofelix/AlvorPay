import { defineTranslations } from '@alvorpay/shared/services';

export const FORM_TEXTS = defineTranslations({
  pt: {
    heading: 'Como quer pagar?',
    method: 'Meio de pagamento',
    walletHint: 'Pago a partir do seu telemóvel',
    cardHint: 'Ainda não disponível',
    noMethods: 'Este comerciante não tem nenhum meio de pagamento disponível para esta compra.',
    cardHeading: 'O pagamento com cartão ainda não está disponível',
    cardDescription:
      'Os dados do cartão serão pedidos apenas na página do banco adquirente, nunca aqui. Escolha outro meio de pagamento.',
    phone: (method: string) => `Número ${method}`,
    phoneHint: 'Por exemplo, 84 123 4567.',
    phoneError: 'Escreva um número de telemóvel moçambicano, com 9 dígitos.',
    pay: (amount: string) => `Pagar ${amount}`,
    pin: 'Nunca pedimos o seu PIN nesta página. Não o partilhe com ninguém.',
    problems: {
      'method-unavailable':
        'Este meio de pagamento não está disponível de momento. Escolha outro, se houver.',
      refused: 'Não foi possível iniciar o pagamento. Contacte o comerciante.',
      unknown:
        'Não recebemos resposta. Verifique a sua internet e tente novamente com os mesmos dados: o pedido repetido não é cobrado duas vezes.',
    },
  },
  en: {
    heading: 'How do you want to pay?',
    method: 'Payment method',
    walletHint: 'Paid from your phone',
    cardHint: 'Not available yet',
    noMethods: 'This merchant has no payment method available for this order.',
    cardHeading: 'Card payment is not available yet',
    cardDescription:
      'Card details will be asked for only on the page of the acquiring bank, never here. Choose another payment method.',
    phone: (method) => `${method} number`,
    phoneHint: 'For example, 84 123 4567.',
    phoneError: 'Enter a Mozambican mobile number, with 9 digits.',
    pay: (amount) => `Pay ${amount}`,
    pin: 'We never ask for your PIN on this page. Do not share it with anyone.',
    problems: {
      'method-unavailable':
        'This payment method is not available at the moment. Choose another, if there is one.',
      refused: 'The payment could not be started. Contact the merchant.',
      unknown:
        'We received no answer. Check your internet connection and try again with the same details: a repeated request is not charged twice.',
    },
  },
});
