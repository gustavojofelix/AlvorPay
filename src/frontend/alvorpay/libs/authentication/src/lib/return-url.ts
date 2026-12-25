/** Accepts only addresses inside the portal, so that a crafted link cannot send people elsewhere. */
export function safeReturnUrl(url: string | null | undefined): string {
  return url && /^\/(?![/\\])/.test(url) ? url : '/';
}
