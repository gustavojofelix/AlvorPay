import { HttpContextToken } from '@angular/common/http';

/** For pages that show the answer of the API itself. An error then stays an HttpErrorResponse. */
export const RAW_ERRORS = new HttpContextToken<boolean>(() => false);
