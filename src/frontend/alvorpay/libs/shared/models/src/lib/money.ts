/** An amount in minor units with its currency, as the API sends it: 15000 MZN is 150.00 MZN. */
export interface Money {
  readonly amount: number;
  readonly currency: string;
}
