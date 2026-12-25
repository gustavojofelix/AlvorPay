import { PAYMENT_METHOD_NAMES } from '@alvorpay/payments';
import { defineTranslations } from '@alvorpay/shared/services';

/** The actions that the backend records today. */
export const AUDIT_ACTION_NAMES = defineTranslations({
  pt: {
    'merchant.registered': 'Comerciante registado',
    'merchant.suspended': 'Comerciante suspenso',
    'merchant.activated': 'Comerciante reativado',
    'merchant.payment-method-enabled': 'Método ativado',
    'merchant.payment-method-disabled': 'Método desativado',
    'application.registered': 'Aplicação registada',
    'credential.issued': 'Chave de API criada',
    'credential.revoked': 'Chave de API revogada',
    'payment-review.closed': 'Revisão fechada',
    'webhook.registered': 'Webhook registado',
    'webhook.removed': 'Webhook removido',
    'webhook.secret-added': 'Segredo de webhook criado',
    'webhook.secret-revoked': 'Segredo de webhook revogado',
    'webhook.sent-again': 'Webhook enviado de novo',
  },
  en: {
    'merchant.registered': 'Merchant registered',
    'merchant.suspended': 'Merchant suspended',
    'merchant.activated': 'Merchant reactivated',
    'merchant.payment-method-enabled': 'Method enabled',
    'merchant.payment-method-disabled': 'Method disabled',
    'application.registered': 'Application registered',
    'credential.issued': 'API key created',
    'credential.revoked': 'API key revoked',
    'payment-review.closed': 'Review closed',
    'webhook.registered': 'Webhook registered',
    'webhook.removed': 'Webhook removed',
    'webhook.secret-added': 'Webhook secret created',
    'webhook.secret-revoked': 'Webhook secret revoked',
    'webhook.sent-again': 'Webhook sent again',
  },
});

/** Some actions end with a payment method. An unknown action is shown as it was recorded. */
export function describeAuditAction(
  action: string,
  names: Readonly<Record<string, string>>,
): string {
  const [name, method] = action.split(':');
  if (!Object.hasOwn(names, name)) {
    return action;
  }
  const methods: Readonly<Record<string, string>> = PAYMENT_METHOD_NAMES;
  return method ? `${names[name]}: ${methods[method] ?? method}` : names[name];
}
