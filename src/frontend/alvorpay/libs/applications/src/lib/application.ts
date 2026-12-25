/** A system of a merchant that uses the API. It has its own keys, payments and webhook. */
export interface Application {
  readonly id: string;
  readonly merchantId: string;
  readonly name: string;
}
