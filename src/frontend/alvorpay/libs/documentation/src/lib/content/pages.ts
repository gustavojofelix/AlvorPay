import { DocumentationPage } from '../article';
import { API_REFERENCE } from './api-reference';
import { AUTHENTICATION } from './authentication';
import { OVERVIEW } from './overview';
import { PAYMENTS } from './payments';
import { QUICKSTART } from './quickstart';
import { WEBHOOKS } from './webhooks';

/** In reading order. */
export const DOCUMENTATION_PAGES: readonly DocumentationPage[] = [
  OVERVIEW,
  QUICKSTART,
  AUTHENTICATION,
  PAYMENTS,
  WEBHOOKS,
  API_REFERENCE,
];
