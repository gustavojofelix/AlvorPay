export interface TableColumn {
  /** Matches the `dsCell` of the template that draws it. */
  readonly key: string;
  readonly heading: string;
  /** Aligns figures to the right, with digits of equal width. */
  readonly numeric?: boolean;
}
