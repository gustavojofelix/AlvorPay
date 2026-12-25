import { PaymentDraft } from '../sandbox-gateway';

/** The same request for a terminal. The address and the key stay as variables. */
export function toCurl(draft: PaymentDraft, idempotencyKey: string): string {
  return [
    'curl "$ALVORPAY_URL/api/v1/payments"',
    '-H "Authorization: Bearer $ALVORPAY_KEY"',
    '-H "Content-Type: application/json"',
    `-H ${quote(`Idempotency-Key: ${idempotencyKey}`)}`,
    `-d ${quote(JSON.stringify(draft, null, 2))}`,
  ].join(' \\\n  ');
}

/** A shell reads everything between single quotes as it is. */
function quote(text: string): string {
  return `'${text.replaceAll("'", `'\\''`)}'`;
}
