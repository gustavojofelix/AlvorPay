/**
 * What the simulated provider does, chosen by the last three digits of the phone number. They mirror
 * `MockScenario` in the Providers module, without the ones that only test AlvorPay itself.
 */
export const SCENARIOS = {
  success: '000',
  insufficientFunds: '001',
  slowSuccess: '002',
  unclear: '005',
  noResponse: '007',
} as const;
export type Scenario = keyof typeof SCENARIOS;
