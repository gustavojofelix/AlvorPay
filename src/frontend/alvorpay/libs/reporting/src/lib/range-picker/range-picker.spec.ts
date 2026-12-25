import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Clock } from '@alvorpay/shared/services';
import { RangePicker } from './range-picker';

describe('RangePicker', () => {
  let fixture: ComponentFixture<RangePicker>;
  let root: HTMLElement;

  beforeEach(async () => {
    localStorage.clear();
    HTMLDialogElement.prototype.showModal = function (this: HTMLDialogElement) {
      this.open = true;
    };
    HTMLDialogElement.prototype.close = function (this: HTMLDialogElement) {
      this.open = false;
    };
    vi.spyOn(TestBed.inject(Clock), 'now').mockReturnValue(new Date('2026-03-18T12:00:00Z'));
    fixture = TestBed.createComponent(RangePicker);
    fixture.componentRef.setInput('range', { from: '2026-03-12', to: '2026-03-18' });
    root = fixture.nativeElement;
    await fixture.whenStable();
  });

  const select = () => root.querySelector('select') as HTMLSelectElement;

  async function choose(value: string): Promise<void> {
    select().value = value;
    select().dispatchEvent(new Event('change'));
    await fixture.whenStable();
  }

  async function apply(from: string, to: string): Promise<void> {
    await choose('custom');
    root.querySelectorAll<HTMLInputElement>('input[type=date]').forEach((input, index) => {
      input.value = [from, to][index];
      input.dispatchEvent(new Event('change'));
    });
    root.querySelector<HTMLElement>('[dsDialogActions]')?.click();
    await fixture.whenStable();
  }

  it('recognises the period in use, and changes to another', async () => {
    expect(select().value).toBe('7');
    await choose('90');
    expect(fixture.componentInstance.range()).toEqual({ from: '2025-12-19', to: '2026-03-18' });
  });

  it('accepts chosen dates and shows them in the list', async () => {
    await apply('2026-01-05', '2026-01-20');
    expect(fixture.componentInstance.range()).toEqual({ from: '2026-01-05', to: '2026-01-20' });
    expect(root.querySelector('dialog')?.open).toBe(false);
    expect(select().selectedOptions[0].textContent).toMatch(/5.*20/);
  });

  it.each([
    ['', '2026-01-20', 'as duas datas'],
    ['2026-01-20', '2026-01-05', 'igual ou posterior'],
    ['2026-03-01', '2026-03-19', 'no futuro'],
    ['2025-01-01', '2026-03-01', 'no máximo 366'],
  ])('refuses %s to %s', async (from, to, message) => {
    await apply(from, to);
    expect(root.textContent).toContain(message);
    expect(root.querySelector('dialog')?.open).toBe(true);
    expect(fixture.componentInstance.range().from).toBe('2026-03-12');
  });
});
