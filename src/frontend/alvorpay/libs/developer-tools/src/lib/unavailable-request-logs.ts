import { Injectable } from '@angular/core';
import { Observable, throwError } from 'rxjs';
import { ApiError } from '@alvorpay/shared/models';
import { RequestLogsGateway } from './request-logs-gateway';

const notIntegrated = (): Observable<never> => throwError(() => new ApiError('not-integrated'));

/** Until the backend keeps a log: the pages say so instead of inventing requests. */
@Injectable()
export class UnavailableRequestLogs implements RequestLogsGateway {
  readonly list = notIntegrated;
  readonly get = notIntegrated;
}
