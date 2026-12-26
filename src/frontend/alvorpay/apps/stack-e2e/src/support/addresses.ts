/** Where the stack runs. The defaults are the ports of `deploy/compose.yaml`. */
export const ADDRESSES = {
  api: process.env['STACK_API_URL'] ?? 'http://localhost:5080',
  merchant: process.env['STACK_MERCHANT_PORTAL_URL'] ?? 'http://localhost:4200',
  developer: process.env['STACK_DEVELOPER_PORTAL_URL'] ?? 'http://localhost:4201',
  admin: process.env['STACK_ADMIN_PORTAL_URL'] ?? 'http://localhost:4202',
  checkout: process.env['STACK_CHECKOUT_URL'] ?? 'http://localhost:4203',
  mail: process.env['STACK_MAIL_URL'] ?? 'http://localhost:8025',
};
