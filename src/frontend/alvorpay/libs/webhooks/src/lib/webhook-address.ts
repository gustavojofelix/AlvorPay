const MAX_LENGTH = 500;

/**
 * The first check of the Webhooks module, repeated here to catch mistakes while typing. The server
 * decides, and checks again every time it connects.
 */
export function isAcceptableAddress(text: string): boolean {
  const url = URL.parse(text);
  return (
    url !== null &&
    url.protocol === 'https:' &&
    url.href.length <= MAX_LENGTH &&
    url.username === '' &&
    url.password === '' &&
    url.hash === '' &&
    // A public name has a dot, and an IP address is not a name.
    /^[^.[\]]+(\.[^.[\]]+)*\.[^.[\]\d][^.[\]]*\.?$/.test(url.hostname)
  );
}
