import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiError } from '@alvorpay/shared/models';
import { Clock } from '@alvorpay/shared/services';
import {
  ApiKey,
  ApiKeysGateway,
  KEY_SCOPES,
  KeyScope,
  MAX_ACTIVE_KEYS,
} from '../api-keys/api-keys-gateway';
import { injectDemoAnswer } from './demo-answer';

const DAY = 86_400_000;

/** Follows the rules of the Merchants module. Changes last until the page is reloaded. */
@Injectable()
export class DemoApiKeys implements ApiKeysGateway {
  private readonly clock = inject(Clock);
  private readonly answer = injectDemoAnswer();
  private readonly keys = new Map<string, readonly ApiKey[]>();
  private created = 0;

  list(applicationId: string): Observable<readonly ApiKey[]> {
    return this.answer(() => this.keysOf(applicationId));
  }

  create(applicationId: string, scopes: readonly KeyScope[]): Observable<string> {
    return this.answer(() => {
      const keys = this.keysOf(applicationId);
      if (keys.filter((key) => key.revokedAt === null).length >= MAX_ACTIVE_KEYS) {
        throw new ApiError('invalid', 'TOO_MANY_CREDENTIALS');
      }
      const keyId = `de00${String(++this.created).padStart(12, '0')}`;
      const createdAt = this.clock.now().toISOString();
      this.keys.set(applicationId, [
        {
          id: keyId,
          keyId,
          environment: 'SANDBOX',
          scopes,
          createdAt,
          lastUsedAt: null,
          revokedAt: null,
        },
        ...keys,
      ]);
      return `alvp_sandbox_${keyId}_DEMO-isto-nao-e-uma-chave-real`;
    });
  }

  rotate(applicationId: string): Observable<string> {
    return this.create(applicationId, KEY_SCOPES);
  }

  revoke(applicationId: string, id: string): Observable<void> {
    return this.answer(() => {
      const revokedAt = this.clock.now().toISOString();
      this.keys.set(
        applicationId,
        this.keysOf(applicationId).map((key) =>
          key.id === id && key.revokedAt === null ? { ...key, revokedAt } : key,
        ),
      );
    });
  }

  /** The first application of a merchant has keys. The others start without any. */
  private keysOf(applicationId: string): readonly ApiKey[] {
    let keys = this.keys.get(applicationId);
    if (!keys) {
      const today = Date.parse(`${this.clock.today()}T09:20:00+02:00`);
      const ago = (days: number) => new Date(today - days * DAY).toISOString();
      const key = (keyId: string, createdAt: string, revokedAt: string | null): ApiKey => ({
        id: keyId,
        keyId,
        environment: 'SANDBOX',
        scopes: KEY_SCOPES,
        createdAt,
        lastUsedAt: null,
        revokedAt,
      });
      keys = applicationId.endsWith('1')
        ? [key('de00aa0000000002', ago(12), null), key('de00aa0000000001', ago(41), ago(11))]
        : [];
      this.keys.set(applicationId, keys);
    }
    return keys;
  }
}
