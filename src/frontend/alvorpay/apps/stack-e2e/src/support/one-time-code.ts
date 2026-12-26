import { createHmac } from 'node:crypto';

const ALPHABET = 'ABCDEFGHIJKLMNOPQRSTUVWXYZ234567';
const STEP = 30_000;
/** The server accepts each code once, so a second sign-in has to wait for the next code. */
const lastStep = new Map<string, number>();

/** What an authenticator app shows for a key: RFC 6238 with SHA-1, 6 digits and 30 seconds. */
export async function oneTimeCode(key: string): Promise<string> {
  while (Math.floor(Date.now() / STEP) === lastStep.get(key)) {
    await new Promise((resolve) => setTimeout(resolve, 500));
  }
  const step = Math.floor(Date.now() / STEP);
  lastStep.set(key, step);
  const counter = Buffer.alloc(8);
  counter.writeBigUInt64BE(BigInt(step));
  const digest = createHmac('sha1', decodeBase32(key)).update(counter).digest();
  const offset = digest[digest.length - 1] & 0xf;
  return String((digest.readUInt32BE(offset) & 0x7fffffff) % 1_000_000).padStart(6, '0');
}

function decodeBase32(text: string): Buffer {
  const bits = Array.from(text.replace(/[\s=]/g, '').toUpperCase(), (letter) =>
    ALPHABET.indexOf(letter).toString(2).padStart(5, '0'),
  ).join('');
  return Buffer.from((bits.match(/.{8}/g) ?? []).map((byte) => parseInt(byte, 2)));
}
