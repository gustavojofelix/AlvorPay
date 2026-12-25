import { TestBed } from '@angular/core/testing';
import { RouterTestingHarness } from '@angular/router/testing';
import { appConfig } from './app.config';

describe('checkout', () => {
  async function open(url: string): Promise<string> {
    localStorage.clear();
    TestBed.configureTestingModule({ providers: appConfig.providers });
    const harness = await RouterTestingHarness.create(url);
    return harness.routeNativeElement?.textContent ?? '';
  }

  it.each(['/', '/checkout', '/checkout/demo/other'])('explains the address %s', async (url) => {
    expect(await open(url)).toContain('Abra a ligação completa');
  });

  it('says that the demonstration is one', async () => {
    expect(await open('/checkout/demo')).toContain('não há pagamentos reais');
  });
});
