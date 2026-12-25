export interface AppConfig {
  readonly environment: 'development' | 'testing' | 'production';
  /** Base address of the AlvorPay API, without a trailing slash. */
  readonly apiBaseUrl: string;
  /** True when invented data is shown. The interface must say so. */
  readonly demonstration: boolean;
}
