import { Injectable, inject } from '@angular/core';
import { Observable, map } from 'rxjs';
import { MerchantPath } from '@alvorpay/authentication';
import { CreatedKeyResponse, KeyResponse } from '@alvorpay/shared/api-contract';
import { Api } from '@alvorpay/shared/services';
import { knownValue } from '@alvorpay/shared/utilities';
import { ApiKey, ApiKeysGateway, KEY_ENVIRONMENTS, KeyScope } from '../api-keys/api-keys-gateway';

@Injectable()
export class HttpApiKeys implements ApiKeysGateway {
  private readonly api = inject(Api);
  private readonly merchant = inject(MerchantPath);

  list(applicationId: string): Observable<readonly ApiKey[]> {
    return this.api
      .get<readonly KeyResponse[]>(this.pathOf(applicationId))
      .pipe(
        map((keys) =>
          keys
            .map((key) => ({ ...key, environment: knownValue(KEY_ENVIRONMENTS, key.environment) }))
            .sort((a, b) => b.createdAt.localeCompare(a.createdAt)),
        ),
      );
  }

  create(applicationId: string, scopes: readonly KeyScope[]): Observable<string> {
    return this.api
      .post<CreatedKeyResponse>(this.pathOf(applicationId), { scopes })
      .pipe(map(({ key }) => key));
  }

  rotate(applicationId: string, id: string): Observable<string> {
    return this.api
      .post<CreatedKeyResponse>(`${this.pathOf(applicationId)}/${id}/rotate`)
      .pipe(map(({ key }) => key));
  }

  revoke(applicationId: string, id: string): Observable<void> {
    return this.api.delete(`${this.pathOf(applicationId)}/${id}`);
  }

  private pathOf(applicationId: string): string {
    return this.merchant.path(`/applications/${applicationId}/keys`);
  }
}
