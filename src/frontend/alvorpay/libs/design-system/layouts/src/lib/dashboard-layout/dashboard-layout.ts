import { ChangeDetectionStrategy, Component } from '@angular/core';

/** Arranges a dashboard. Mark each part with `dsStats`, `dsMain` or `dsAside`; the rest goes below. */
@Component({
  selector: 'ds-dashboard-layout',
  templateUrl: './dashboard-layout.html',
  styleUrl: './dashboard-layout.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class DashboardLayout {}
