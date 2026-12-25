import { toCurl } from './to-curl';

const DRAFT = {
  merchantReference: 'ORDER-1042',
  amount: 15000,
  currency: 'MZN',
  method: 'MPESA',
  customerPhoneNumber: '258841234000',
};

describe('toCurl', () => {
  it('writes the request with the key as a variable', () => {
    const command = toCurl(DRAFT, 'key-1');
    expect(command).toContain('-H "Authorization: Bearer $ALVORPAY_KEY" \\\n');
    expect(command).toContain("-H 'Idempotency-Key: key-1'");
    expect(command).toContain('"amount": 15000');
  });

  it('does not let a value end the quotes and run a command', () => {
    const command = toCurl({ ...DRAFT, merchantReference: "'; rm -rf / #" }, 'key-1');
    expect(command).toContain(`"'\\''; rm -rf / #"`);
  });
});
