/**
 * Development only. The browser sees one origin, as it does in production, so the session cookie
 * works and the API needs no CORS. Set ALVORPAY_API_URL when the API runs somewhere else.
 */
const target = process.env.ALVORPAY_API_URL ?? 'http://localhost:5080';

export default {
  '/api': { target, secure: false, changeOrigin: false },
};
