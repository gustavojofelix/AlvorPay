import { TestBed } from '@angular/core/testing';
import { Pagination } from './pagination';

describe('Pagination', () => {
  it('offers only the directions that exist', async () => {
    const fixture = TestBed.createComponent(Pagination);
    fixture.componentRef.setInput('hasPrevious', false);
    fixture.componentRef.setInput('hasNext', true);
    const next = vi.fn();
    fixture.componentInstance.next.subscribe(next);
    await fixture.whenStable();
    const [back, forward]: HTMLButtonElement[] = Array.from(
      fixture.nativeElement.querySelectorAll('button'),
    );
    expect([back.disabled, forward.disabled]).toEqual([true, false]);
    forward.click();
    expect(next).toHaveBeenCalledTimes(1);
  });
});
