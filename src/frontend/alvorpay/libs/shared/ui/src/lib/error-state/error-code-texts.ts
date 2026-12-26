import { ApiErrorKind } from '@alvorpay/shared/models';
import { I18n, defineTranslations, toApiError } from '@alvorpay/shared/services';
import { ERROR_TEXTS } from './error-texts';

/**
 * What a person can do about a refusal of the API, by its stable code. The API can add codes, so any
 * other one is explained by its kind.
 */
const CODE_TEXTS = defineTranslations({
  pt: {
    ALREADY_MEMBER: 'Esta pessoa já pertence à empresa.',
    ALREADY_STAFF: 'Esta pessoa já tem uma função na equipa.',
    ALREADY_SUBSCRIBED: 'Este comerciante já tem uma subscrição ativa.',
    AMOUNT_OUTSIDE_LIMITS: 'O valor está fora dos limites da empresa.',
    APPLICATION_DISABLED: 'A aplicação está desativada.',
    CANCELLATION_NOT_SUPPORTED: 'O operador não permite cancelar este pagamento.',
    CODE_INVALID: 'O código está errado ou já foi usado.',
    CONCURRENT_CHANGE: 'Outra pessoa alterou isto ao mesmo tempo. Atualize e tente novamente.',
    DAILY_LIMIT_REACHED: 'O limite diário da empresa foi atingido.',
    DAY_NOT_OVER: 'Só é possível reconciliar um dia que já terminou.',
    DELIVERY_NOT_DEAD: 'Este evento já não está por entregar.',
    IDEMPOTENCY_KEY_REUSED: 'Este pedido já foi enviado com outros dados. Comece de novo.',
    INVALID_INVOICE_LINE: 'A linha da fatura não é válida.',
    INVALID_LIMITS: 'Os limites não são válidos: o mínimo não pode ser superior ao máximo.',
    INVALID_NOTE: 'Escreva uma nota mais curta, e indique sempre o motivo de uma recusa.',
    INVALID_PERIOD: 'O período não é válido.',
    INVALID_PLAN:
      'Os dados do plano não são válidos. O código só tem maiúsculas, algarismos, hífenes e sublinhados.',
    INVALID_RESOLUTION: 'Explique em 1000 caracteres, no máximo, o que encontrou e fez.',
    INVALID_SUBSCRIPTION_START:
      'A subscrição pode começar até 31 dias atrás, e nunca antes de a anterior terminar.',
    INVALID_WEBHOOK_URL: 'Use um endereço https com um nome de domínio público.',
    INVOICE_INCOMPLETE: 'A fatura precisa de pelo menos uma linha.',
    INVOICE_NOT_CANCELLABLE: 'Esta fatura já não pode ser cancelada.',
    INVOICE_NOT_DRAFT: 'Só um rascunho pode ser alterado.',
    INVOICE_NOT_ISSUED: 'Esta fatura não está por pagar.',
    ITEM_NOT_OPEN: 'Esta discrepância já foi resolvida.',
    LAST_ADMINISTRATOR: 'A plataforma precisa de pelo menos um administrador ativo.',
    LAST_OWNER: 'Uma empresa precisa de pelo menos um proprietário.',
    LAST_WEBHOOK_SECRET: 'O último segredo não pode ser revogado.',
    LINK_INVALID: 'A ligação expirou ou já foi usada.',
    MERCHANT_NOT_VERIFIED: 'A empresa ainda não foi verificada.',
    MERCHANT_SUSPENDED: 'A empresa está suspensa e não pode iniciar pagamentos.',
    OWNER_REQUIRED: 'Só um proprietário pode nomear, alterar ou remover outro.',
    OWN_ACCOUNT: 'Peça a outro administrador para alterar o seu próprio acesso.',
    PARTIAL_REFUND_NOT_SUPPORTED: 'O operador só aceita o reembolso do valor total.',
    PASSWORD_NOT_ACCEPTED:
      'Escolha outra palavra-passe: esta é demasiado comum ou curta, ou a atual não está correta.',
    PAYMENT_METHOD_NOT_AVAILABLE: 'Este método de pagamento não está disponível.',
    PAYMENT_METHOD_NOT_ENABLED: 'Este método de pagamento não está ativo para a empresa.',
    PAYMENT_NOT_CANCELLABLE: 'Este pagamento já não pode ser cancelado.',
    PAYMENT_NOT_FINISHED: 'O pagamento ainda não terminou.',
    PAYMENT_NOT_REFUNDABLE: 'Este pagamento não pode ser reembolsado.',
    PLAN_CODE_TAKEN: 'Já existe um plano com este código.',
    PLAN_RETIRED: 'Este plano já não aceita subscrições.',
    PROFILE_INCOMPLETE: 'Preencha primeiro os dados obrigatórios da empresa.',
    PROVIDER_NOT_FOUND: 'Este ambiente não tem esse operador.',
    PROVIDER_STATEMENTS_NOT_AVAILABLE: 'Este operador não fornece extratos.',
    RECONCILIATION_ALREADY_RUNNING: 'A reconciliação deste dia já está em curso.',
    REFUND_NOT_SUPPORTED: 'O operador não permite reembolsos.',
    REFUND_TOO_LARGE: 'O valor é superior ao que ainda pode ser reembolsado.',
    SECOND_FACTOR_ALREADY_SET: 'A aplicação de autenticação já está configurada.',
    SEPARATE_ACCOUNT_REQUIRED:
      'Este email já tem outro tipo de acesso. Use um endereço diferente para esta função.',
    SUBSCRIPTION_ALREADY_CANCELLED: 'Esta subscrição já foi cancelada.',
    TOO_MANY_CREDENTIALS: 'Já existem duas chaves ativas. Revogue uma primeiro.',
    TOO_MANY_WEBHOOK_SECRETS: 'Já existem dois segredos ativos. Revogue um primeiro.',
    VERIFICATION_ALREADY_REQUESTED: 'A verificação já foi pedida.',
    VERIFICATION_NOT_REQUESTED: 'A empresa ainda não pediu a verificação.',
    VERIFIED_DETAILS_LOCKED: 'Estes dados já foram verificados e só a equipa da Alvor os altera.',
    WEBHOOK_ALREADY_REGISTERED: 'Esta aplicação já tem um endereço.',
  },
  en: {
    ALREADY_MEMBER: 'This person already belongs to the business.',
    ALREADY_STAFF: 'This person already has a staff role.',
    ALREADY_SUBSCRIBED: 'This merchant already has an active subscription.',
    AMOUNT_OUTSIDE_LIMITS: 'The amount is outside the limits of the business.',
    APPLICATION_DISABLED: 'The application is disabled.',
    CANCELLATION_NOT_SUPPORTED: 'The provider cannot cancel this payment.',
    CODE_INVALID: 'The code is wrong or was already used.',
    CONCURRENT_CHANGE: 'Someone else changed this at the same time. Refresh and try again.',
    DAILY_LIMIT_REACHED: 'The daily limit of the business has been reached.',
    DAY_NOT_OVER: 'Only a day that has ended can be reconciled.',
    DELIVERY_NOT_DEAD: 'This event is no longer undelivered.',
    IDEMPOTENCY_KEY_REUSED: 'This request was already sent with other details. Start again.',
    INVALID_INVOICE_LINE: 'The invoice line is not valid.',
    INVALID_LIMITS: 'The limits are not valid: the lowest cannot be above the highest.',
    INVALID_NOTE: 'Write a shorter note, and always give the reason for a refusal.',
    INVALID_PERIOD: 'The period is not valid.',
    INVALID_PLAN:
      'The plan is not valid. Its code has only capital letters, digits, hyphens and underscores.',
    INVALID_RESOLUTION: 'Explain in up to 1000 characters what you found and did.',
    INVALID_SUBSCRIPTION_START:
      'A subscription can start up to 31 days ago, and never before the previous one ends.',
    INVALID_WEBHOOK_URL: 'Use an https address with a public domain name.',
    INVOICE_INCOMPLETE: 'The invoice needs at least one line.',
    INVOICE_NOT_CANCELLABLE: 'This invoice can no longer be cancelled.',
    INVOICE_NOT_DRAFT: 'Only a draft can be changed.',
    INVOICE_NOT_ISSUED: 'This invoice is not awaiting payment.',
    ITEM_NOT_OPEN: 'This discrepancy is already resolved.',
    LAST_ADMINISTRATOR: 'The platform needs at least one active administrator.',
    LAST_OWNER: 'A business needs at least one owner.',
    LAST_WEBHOOK_SECRET: 'The last secret cannot be revoked.',
    LINK_INVALID: 'The link has expired or was already used.',
    MERCHANT_NOT_VERIFIED: 'The business has not been verified yet.',
    MERCHANT_SUSPENDED: 'The business is suspended and cannot start payments.',
    OWNER_REQUIRED: 'Only an owner can appoint, change or remove another.',
    OWN_ACCOUNT: 'Ask another administrator to change your own access.',
    PARTIAL_REFUND_NOT_SUPPORTED: 'The provider can only refund the full amount.',
    PASSWORD_NOT_ACCEPTED:
      'Choose another password: this one is too common or short, or the current one is wrong.',
    PAYMENT_METHOD_NOT_AVAILABLE: 'This payment method is not available.',
    PAYMENT_METHOD_NOT_ENABLED: 'This payment method is not enabled for the business.',
    PAYMENT_NOT_CANCELLABLE: 'This payment can no longer be cancelled.',
    PAYMENT_NOT_FINISHED: 'The payment has not finished yet.',
    PAYMENT_NOT_REFUNDABLE: 'This payment cannot be refunded.',
    PLAN_CODE_TAKEN: 'A plan with this code already exists.',
    PLAN_RETIRED: 'This plan no longer accepts subscriptions.',
    PROFILE_INCOMPLETE: 'First fill in the required details of the business.',
    PROVIDER_NOT_FOUND: 'This environment has no such provider.',
    PROVIDER_STATEMENTS_NOT_AVAILABLE: 'This provider supplies no statements.',
    RECONCILIATION_ALREADY_RUNNING: 'This day is already being reconciled.',
    REFUND_NOT_SUPPORTED: 'The provider does not support refunds.',
    REFUND_TOO_LARGE: 'The amount is more than can still be refunded.',
    SECOND_FACTOR_ALREADY_SET: 'The authenticator app is already set up.',
    SEPARATE_ACCOUNT_REQUIRED:
      'This email already has another kind of access. Use a different address for this role.',
    SUBSCRIPTION_ALREADY_CANCELLED: 'This subscription is already cancelled.',
    TOO_MANY_CREDENTIALS: 'There are already two active keys. Revoke one first.',
    TOO_MANY_WEBHOOK_SECRETS: 'There are already two active secrets. Revoke one first.',
    VERIFICATION_ALREADY_REQUESTED: 'The verification was already requested.',
    VERIFICATION_NOT_REQUESTED: 'The business has not asked for verification yet.',
    VERIFIED_DETAILS_LOCKED: 'These details are verified, and only Alvor staff can change them.',
    WEBHOOK_ALREADY_REGISTERED: 'This application already has an address.',
  },
});

/** Explains any failure in the current language. */
export function describeError(error: unknown, i18n: I18n): string {
  const { kind, code }: { kind: ApiErrorKind; code: string | null } = toApiError(error);
  const known: Readonly<Record<string, string>> = CODE_TEXTS[i18n.language()];
  return code && Object.hasOwn(known, code)
    ? known[code]
    : ERROR_TEXTS[i18n.language()].kinds[kind];
}
