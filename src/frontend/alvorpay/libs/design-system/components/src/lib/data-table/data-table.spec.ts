import { Component, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { Cell } from './cell';
import { DataTable } from './data-table';

@Component({
  imports: [Cell, DataTable],
  template: `
    <ds-data-table caption="Pagamentos" [columns]="columns" [rows]="rows" [loading]="loading()">
      <ng-template dsCell="amount" [dsCellOf]="rows" let-row>{{ row.amount }}</ng-template>
      <ng-template dsCell="name" [dsCellOf]="rows" let-row>{{ row.name }}</ng-template>
    </ds-data-table>
  `,
})
class Host {
  readonly loading = signal(true);
  readonly columns = [
    { key: 'name', heading: 'Nome' },
    { key: 'amount', heading: 'Valor', numeric: true },
  ];
  readonly rows = [{ id: '1', name: 'Loja', amount: 10 }];
}

describe('DataTable', () => {
  it('shows placeholders while loading, then each cell under its own heading', async () => {
    const fixture = TestBed.createComponent(Host);
    await fixture.whenStable();
    const table: HTMLElement = fixture.nativeElement.querySelector('table');
    expect(table.getAttribute('aria-busy')).toBe('true');
    expect(table.textContent).not.toContain('Loja');

    fixture.componentInstance.loading.set(false);
    await fixture.whenStable();
    const cells = Array.from(table.querySelectorAll('tbody td')).map((cell) =>
      cell.textContent?.replace(/\s+/g, ''),
    );
    expect(cells).toEqual(['NomeLoja', 'Valor10']);
    expect(table.querySelector('caption')?.textContent).toContain('Pagamentos');
  });
});
